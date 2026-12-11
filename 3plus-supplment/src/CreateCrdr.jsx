import {populateCrdrTemplateCharges} from './crdrTemplateProfitShare'
import { calculateCrdrProfitShare, placeCrdrProfitShareCalculation, refreshCrdrProfitShareCalculations } from './crdrProfitShareCalculator'
import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
import CrdrAgentMappingDialog from './components/CrdrAgentMappingDialog'
import {useCrdrReconciliationPrompt} from './useCrdrReconciliationPrompt'
import {getCrdrReconciliationIssue} from './crdrReconciliation'
import { useCrdrAgentMappingPrompt } from './useCrdrAgentMappingPrompt'
import { resolveCrdrAgentMapping, saveCrdrAgentMapping } from "./api/crdrAgentMappings";
import { getCrdrSettlement } from "./crdrProfitShare";
import React, { useCallback, useEffect, useRef, useState } from "react";
import { createPortal } from "react-dom";
import { useSelector } from "react-redux";
import { Link } from "react-router-dom";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import "./CreateCrdr.css";
import { searchAgentCompaniesByName } from "./api/agentCompanies";
import { extractCrdrDocument, saveCrdr } from "./api/crdrs";
import { getCrdrTemplateByAgentId } from "./api/ListCrdrTemplate";
import { selectAuth } from "./store/slices/authSlice";
import DocumentDropzone from "./components/DocumentDropzone";
import CrdrDocumentPreview from "./components/CrdrDocumentPreview";
import { chooseCrdrShipmentBill, getCrdrBillLabel, getCrdrShipmentQueries } from "./crdrShipmentSelection";
import { getCrdrAgentReference, getCrdrCreateBlocker, getCrdrCurrencyBlocker, getCrdrHouseBillNotice, getCrdrNetAmountIssue } from "./crdrReview";
import { getCrdrPaymentTerms } from "./crdrTerms";
import { buildCrdrInvoicePayload, getCrdrUserId, parseCrdrDocumentDate as parseDocumentDate } from "./crdrInvoiceData";
import { getCrdrHblCount, getCrdrChargeAmounts, getCrdrContainerChargeIssue, getCrdrContainerCounts } from "./crdrContainerCharges";
import { resolveCrdrPrintedAgent } from "./crdrAgentSelection";
import CrdrAgentAutocomplete from "./components/CrdrAgentAutocomplete";
import CrdrPrintButton from "./components/CrdrPrintButton";
import { buildCrdrPrintReport, getConfirmedCrdrHeader } from "./crdrPrintReport";
import { crdrAirImportEnabled as airImportEnabled, crdrExtractionEnabled as extractionEnabled, findCrdrBatchShipment } from "./api/crdrBatch";

const workflowSteps = ["Import note", "Shipment", "Charges", "Create invoice"];

const DatePickerPopperContainer = ({ children }) => {
	if (typeof document === "undefined") return children;
	return createPortal(children, document.body);
};

const toNumber = (value) => {
	const parsed = Number(value);
	return Number.isFinite(parsed) ? parsed : 0;
};


const createLine = (overrides = {}) => ({
	id: overrides.id ?? `line-${Date.now()}-${Math.random().toString(16).slice(2)}`,
	description: overrides.description ?? "",
	debit: overrides.debit ?? 0,
	credit: overrides.credit ?? 0,
	perContainer: overrides.perContainer === true,
    perHbl: overrides.perHbl === true,
    isProfitShare: isCrdrProfitShare(overrides),
    isProfitShareDestination: overrides.isProfitShareDestination === true,
    profitShareCalculation: overrides.profitShareCalculation ?? null,
});

const getTemplateOptionKey = (template, fallback = "") => {
	if (!template || typeof template !== "object") return String(fallback);
	return String(
		template.headerId ??
			template.HeaderId ??
			template.name ??
			template.templateName ??
			fallback
	);
};

const parseMaybeJson = (payload) => {
	if (typeof payload !== "string") return payload;
	try {
		return JSON.parse(payload);
	} catch {
		return payload;
	}
};

const getErrorMessage = (err, fallback) => {
	const data = parseMaybeJson(err?.response?.data ?? err?.data);
	if (typeof data === "string" && data.trim()) return data.trim();
	if (data && typeof data === "object") {
		const message =
			data.message || data.error || data.title || data.detail || data.msg;
		if (typeof message === "string" && message.trim()) return message.trim();
	}
	if (typeof err?.message === "string" && err.message.trim()) return err.message;
	return fallback;
};

function ChargeAmountInput({ label, line, value, extended, onChange, basis = "container", disabled = false }) {
	return <div className="crdr-charge-value">
		{extended !== null && <output className="crdr-charge-extended" aria-label={`${label} total, line ${line}`}>
			{extended.toFixed(2)}
		</output>}
		<label className={extended !== null ? "crdr-charge-rate" : undefined}>
			{extended !== null && <span>Rate</span>}
			<input type="number" disabled={disabled} aria-label={`${label}${extended !== null ? ` per ${basis}` : ""}, line ${line}`}
				value={value} onChange={(event) => onChange(event.target.value)} />
		</label>
	</div>;
}

function ReviewNotice({ id, children }) {
	return (
		<div id={id} className="crdr-review-notice" role="status">
			<svg aria-hidden="true" viewBox="0 0 20 20" fill="none" stroke="currentColor" strokeWidth="1.5">
				<circle cx="10" cy="10" r="7.5" />
				<path d="M10 6v4.5m0 3h.01" strokeLinecap="round" />
			</svg>
			<span>{children}</span>
		</div>
	);
}

function CreateCrdr({ initialData = {}, title = "Create CRDR", onCancel = null, onPrepare, initialFile, reviewIssue }) {
	const [activeStep, setActiveStep] = useState(initialData.activeStep ?? 1);
	const [changeSourceOpen, setChangeSourceOpen] = useState(false);
	const workspaceRef = useRef(null);
	const auth = useSelector(selectAuth);
	const currentUser = auth?.user ?? null;
	const userIdForPayload = getCrdrUserId(currentUser);

	const parseDate = (value) => {
		if (!value) return null;
		const date = value instanceof Date ? value : new Date(value);
		return Number.isNaN(date.getTime()) ? null : date;
	};

	const [agent, setAgent] = useState(initialData?.agent ?? "");
	const [agentId, setAgentId] = useState(initialData?.agentId ?? null);
	const [agentIssue, setAgentIssue] = useState(initialData.agentIssue ?? "");
	const { prompt: mappingPrompt, requestMapping } = useCrdrAgentMappingPrompt();
	const reconciliationPrompt = useCrdrReconciliationPrompt();
	const [agentMapping, setAgentMapping] = useState(initialData.agentMapping ?? null);
	const [mappingLoading, setMappingLoading] = useState(false);
	const [mappingNotice, setMappingNotice] = useState('');
	const [mappingError, setMappingError] = useState('');
	const agentEdited = useRef(Boolean(initialData.agentEdited));
	const [agentReferenceOverride, setAgentReferenceOverride] = useState(initialData?.agentReference ?? null);
	const [templateKey, setTemplateKey] = useState(
		initialData?.templateHeaderId ?? initialData?.headerId ?? initialData?.templateName ?? ""
	);
	const [templateOptions, setTemplateOptions] = useState([]);
	const [refSearchTerm, setRefSearchTerm] = useState(initialData?.ref ?? "");
	const [selectedBL, setSelectedBL] = useState(initialData?.bl ?? "");
	const shipmentSearchLabel = airImportEnabled ? "PLUS reference, HBL, MBL, HAWB, or MAWB" : "PLUS reference, HBL, or MBL";
	const [blList, setBlList] = useState(
		Array.isArray(initialData?.blList) ? initialData.blList : []
	);
	const [refLookupError, setRefLookupError] = useState(null);
	const [refSearching, setRefSearching] = useState(false);
	const [refPayload, setRefPayload] = useState(initialData.refPayload ?? null);
	const [resolvedReference, setResolvedReference] = useState(initialData.refPayload ? initialData.ref : "");
	const [documentFile, setDocumentFile] = useState(initialFile ?? null);
	const [documentDraft, setDocumentDraft] = useState(initialData.documentDraft ?? null);
	const [documentApplied, setDocumentApplied] = useState(Boolean(initialData.documentApplied));
	const [documentError, setDocumentError] = useState(null);
	const [extractingDocument, setExtractingDocument] = useState(false);
	const [preparedSource, setPreparedSource] = useState(initialData.preparedSource ?? null);
	const [templateError, setTemplateError] = useState(null);
	const [templateLoading, setTemplateLoading] = useState(false);
	const [saveError, setSaveError] = useState(null);
	const [saveSuccess, setSaveSuccess] = useState(null);
	const [printReport, setPrintReport] = useState(null);
	const [saveLoading, setSaveLoading] = useState(false);
	const [invoicePostDate, setInvoicePostDate] = useState(
		parseDate(initialData?.invoicePostDate) ?? new Date()
	);
	const [invoiceDate, setInvoiceDate] = useState(
		parseDate(initialData?.invoiceDate) ?? (initialData.preparedSource?.kind === "import" ? null : new Date())
	);
	const initialTerms = () => getCrdrPaymentTerms(invoiceDate, {
		dueDate: parseDate(initialData?.dueDate), term: initialData?.netTerm,
	});
	const [dueDate, setDueDate] = useState(() => initialTerms().dueDate);
	const [netTerm, setNetTerm] = useState(() => initialTerms().term);
	const [crdrNumber, setCrdrNumber] = useState(
		initialData?.crdrNo ?? initialData?.crdrNumber ?? ""
	);

	const [items, setItems] = useState(() => {
		if (Array.isArray(initialData?.items) && initialData.items.length) {
			return initialData.items.map((row, idx) =>
				createLine({
					id: row.id ?? `seed-${idx}`,
					description: row.description ?? row.fDescription ?? "",
					debit: row.debit ?? row.fDebit ?? 0,
					credit: row.credit ?? row.fCredit ?? 0,
					perContainer: row.perContainer,
                    perHbl: row.perHbl,
                    isProfitShare: isCrdrProfitShare(row),
                    isProfitShareDestination: row.isProfitShareDestination === true,
                    profitShareCalculation: row.profitShareCalculation,
				})
			);
		}
		return [createLine({ id: "seed-0" })];
	});

	const updateItem = (id, field, value) => {
		setItems((prev) =>
			prev.map((it) => (it.id === id ? { ...it, [field]: value, ...(value && field === "perHbl" ? { perContainer: false } : value && field === "perContainer" ? { perHbl: false } : {}) } : it))
		);
	};

	const addItem = () => {
		const next = createLine();
		setItems((prev) => [...prev, next]);
	};

	const removeItem = (id) => {
		setItems((prev) => {
			if (prev.length <= 1) return prev;
			return prev.filter((it) => it.id !== id);
		});
	};

	const resetCrdrForm = useCallback(() => {
		setAgent("");
		setAgentId(null);
		setAgentIssue("");
		agentEdited.current = false;
		setAgentReferenceOverride(null);
		setTemplateKey("");
		setTemplateOptions([]);
		setTemplateError(null);
		const today = new Date();
		const payment = getCrdrPaymentTerms(today);
		setInvoiceDate(today);
		setNetTerm(payment.term);
		setDueDate(payment.dueDate);
		setCrdrNumber("");
		setItems([createLine({ id: "seed-0" })]);
	}, []);

	const internalCancel = () => {
		if (typeof onCancel === "function") return onCancel();
		if (typeof window !== "undefined" && window.history?.length) {
			window.history.back();
		}
	};

	const handleSave = async () => {
		if (isSaveDisabled) return;
		setSaveError(null);
		setSaveSuccess(null);
		setSaveLoading(true);
		try {
			const payload = buildCrdrInvoicePayload({
				refPayload, selectedBL, agentId, invoicePostDate, invoiceDate, dueDate, netTerm,
				crdrNumber, items, agentReference, userId: userIdForPayload, preparedSource,
			});
			if (onPrepare) {
				const issue = onPrepare(payload, {
					ref: resolvedReference, bl: selectedBL, blList, refPayload, agent, agentId, agentReference: agentReferenceOverride,
					invoiceDate, invoicePostDate, dueDate, netTerm, crdrNumber, items, preparedSource,
					documentDraft, documentApplied, agentMapping, activeStep: 4, agentEdited: agentEdited.current,
				});
				if (issue) setSaveError(issue);
				return;
			}
			const response = await saveCrdr(payload, { userId: userIdForPayload });
			if (response?.success !== true) throw new Error(response?.message || "PLUS did not confirm the save. Check the CR/DR list before retrying.");
			const header = getConfirmedCrdrHeader(response);
			const number = header?.fCrDbNo;
			setPrintReport(buildCrdrPrintReport(header, payload, {
				agent, reference: resolvedReference, bill: selectedBL, airBills: refPayload?.airImport?.bills,
			}));
			const message = response?.message || "CRDR saved successfully.";
			setSaveSuccess(number && !message.includes(number) ? `${message} CRDR No: ${number}` : message);
		} catch (err) {
			setSaveError(getErrorMessage(err, "Unable to save CRDR."));
		} finally {
			setSaveLoading(false);
		}
	};

	const handleAutoPopulateHeader = () => {
		const payment = getCrdrPaymentTerms(invoiceDate, { dueDate, term: netTerm });
		setNetTerm(payment.term);
		setDueDate(payment.dueDate);

		if (!crdrNumber) {
			const seed = (refSearchTerm || selectedBL || "CRDR").toString().trim();
			const compact = seed.replace(/[^a-zA-Z0-9-]/g, "");
			setCrdrNumber(compact ? `CRDR-${compact}` : `CRDR-${Date.now()}`);
		}
	};

	const selectAgent = (company) => {
		if (!company) return;
		agentEdited.current = true;
		setAgent(company.companyName ?? "");
		setAgentId(company.companyId ?? null);
		setAgentIssue("");
		setTemplateOptions([]);
		setTemplateKey("");
	};

	const handleAgentChange = (value) => {
		agentEdited.current = true;
		setAgent(value);
		setAgentId(null);
		setTemplateOptions([]);
		setTemplateKey("");
	};

	const handleRefChange = (value) => {
		setRefSearchTerm(value);
		setRefLookupError(null);
	};

	const handleBlChange = (value) => {
		setSelectedBL(value);
		if (preparedSource) return;
		const payment = getCrdrPaymentTerms(invoiceDate);
		setNetTerm(payment.term);
		setDueDate(payment.dueDate);
		setCrdrNumber("");
		setItems([createLine({ id: "seed-0" })]);
	};

	const doRefSearch = (event) => {
		event.preventDefault();
		if (!refSearching && !extractingDocument && !saveLoading) void lookupShipment(refSearchTerm);
	};

	const lookupShipment = async (reference, extracted = null) => {
		const query = reference.trim().toUpperCase();
		const resetShipment = () => {
			setBlList([]);
			setSelectedBL("");
			setRefPayload(null);
			if (!preparedSource && !extracted && !agentEdited.current) {
				resetCrdrForm();
			}
		};
		setRefSearchTerm(query);
		setResolvedReference("");
		if (!getCrdrShipmentQueries(query, extracted).length) {
			setRefLookupError(`Enter a ${shipmentSearchLabel}.`);
			resetShipment();
			return;
		}

		setRefLookupError(null);
		setRefSearching(true);
		try {
			const match = await findCrdrBatchShipment(query, extracted, undefined,
				preparedSource?.reference === query ? preparedSource.bl : "");
			if (!match) {
				resetShipment();
				setRefLookupError(!airImportEnabled && /^AI-?\d/i.test(query)
					? "CR/DR creation supports ocean imports only. Enter an ocean import reference, HBL, or MBL."
					: "No shipment matched the reference or bill number.");
				return;
			}
			const { refPayload: payload, reference: resolved } = match;
			const master = payload.tOIMMainDto;
			const houses = Array.isArray(payload.tOIHMainDtos) ? payload.tOIHMainDtos : [];
			setRefPayload(payload);
			setRefSearchTerm(resolved);
			setResolvedReference(resolved);

			const mbl = (master?.fMblno || "").toString().trim();
			const hbls = houses
				.map((row) => (row?.fHblno || "").toString().trim())
				.filter(Boolean);

			const list = payload.airImport?.bills.map((bill) => bill.billNumber) ?? [mbl, ...hbls].filter(Boolean);
			setBlList([...new Set(list)]);
			setSelectedBL(match.selectedBill ?? chooseCrdrShipmentBill({ master: mbl, houses: hbls, extracted,
				preparedBill: preparedSource?.reference === resolved ? preparedSource.bl : "" }));

			const company = payload?.tCompany ?? null;
			const agentName =
				(match.agentName || company?.fSname || company?.fFname || "").toString().trim();
			const agentIdValue = match.agentId ?? company?.fId ?? master?.fAgent ?? null;
			if (!extracted && preparedSource?.kind !== "import" && !agentEdited.current) {
				setAgent(agentName);
				setAgentId(agentIdValue);
				setAgentIssue("");
			}
			if (!list.length) {
				setRefLookupError(payload.airImport ? "No airway bills were found for this reference." : "No bills of lading were found for this reference.");
			}
		} catch (err) {
			resetShipment();
			setRefLookupError(err.response?.status === 404
				? "Shipment not found for this reference. Check the reference and search again."
				: getErrorMessage(err, "Unable to look up the shipment."));
		} finally {
			setRefSearching(false);
		}
	};

	const hasShipment = Boolean(!refSearching && refPayload && selectedBL &&
		blList.includes(selectedBL) && resolvedReference === refSearchTerm.trim());
	const isAirShipment = Boolean(refPayload?.airImport && resolvedReference === refSearchTerm.trim());
	const isOceanShipment = Boolean(refPayload?.tOIMMainDto && !refSearching && resolvedReference === refSearchTerm.trim());
	const containerCounts = getCrdrContainerCounts(isOceanShipment ? refPayload : null, hasShipment ? selectedBL : "");
	const containerCount = containerCounts.selected;
    const hblCount = getCrdrHblCount(isOceanShipment ? refPayload : null, hasShipment ? selectedBL : "");
	const itemAmount = (item) => getCrdrChargeAmounts(item, containerCount, hblCount).net;
	const [profitShareMode, setProfitShareMode] = useState(()=>initialData.items?.find(line=>line.profitShareCalculation)?.profitShareCalculation.mode||'percent');
    const [profitShareValue, setProfitShareValue] = useState(()=>initialData.items?.find(line=>line.profitShareCalculation)?.profitShareCalculation.value??'');
    const profitSharePreview = calculateCrdrProfitShare(items, profitShareMode, profitShareValue, containerCount, hblCount);
    const appliedProfitShare = items.find((line) => line.profitShareCalculation);
    const appliedProfitShareIssue = appliedProfitShare ? calculateCrdrProfitShare(items, appliedProfitShare.profitShareCalculation.mode, appliedProfitShare.profitShareCalculation.value, containerCount, hblCount).issue : '';
    useEffect(() => {
      setItems((current) => refreshCrdrProfitShareCalculations(current, containerCount, hblCount));
    }, [items, containerCount, hblCount]);
    const applyProfitShare = () => {
      if (profitSharePreview.issue || !profitSharePreview.amount || saveLoading) return;
      setItems(current=>placeCrdrProfitShareCalculation(current,{mode:profitShareMode,value:Number(profitShareValue)},profitSharePreview).map(line=>line.id?line:createLine(line)));
    };
    const subtotal = items.reduce((sum, item) => sum + itemAmount(item), 0);
	const settlement = getCrdrSettlement(preparedSource, subtotal);
	const templateAgentId = hasShipment ? agentId : null;

	useEffect(() => {
		setTemplateOptions([]);
		setTemplateKey("");
		setTemplateError(null);
		if (!templateAgentId) {
			setTemplateLoading(false);
			return;
		}
		let active = true;
		setTemplateLoading(true);

		(async () => {
			try {
				const templates = await getCrdrTemplateByAgentId(templateAgentId);
				if (!active) return;
				const nextTemplates = Array.isArray(templates)
					? templates.filter((template) => Array.isArray(template.details) && template.details.length)
					: [];
				setTemplateOptions(nextTemplates);
				if (nextTemplates.length === 1) setTemplateKey(getTemplateOptionKey(nextTemplates[0], 0));
			} catch (err) {
				if (!active) return;
				setTemplateError(
					getErrorMessage(err, "Unable to load CRDR template for this agent.")
				);
			} finally {
				if (active) setTemplateLoading(false);
			}
		})();

		return () => {
			active = false;
		};
	}, [templateAgentId]);

	const isPrepared = Boolean(preparedSource);
	const prepareSource = (kind, label, fields = {}) => {
		setAgentMapping(null); setMappingNotice(''); setMappingError('');
		setPreparedSource({ kind, label, reference: resolvedReference, bl: selectedBL, ...fields });
		setChangeSourceOpen(false);
		setSaveSuccess(null);
		setSaveError(null);
	};

	const selectedTemplate = templateOptions.find((template, index) => getTemplateOptionKey(template, index) === templateKey);
	const populateTemplate = () => {
		if (!hasShipment || !selectedTemplate || templateLoading || saveLoading || extractingDocument) return;
		const payment = getCrdrPaymentTerms(invoiceDate, { term: selectedTemplate.term });
		setNetTerm(payment.term);
		setDueDate(payment.dueDate);
		try {
          const charges = populateCrdrTemplateCharges(selectedTemplate, containerCount, hblCount);
          setItems(charges.map((row) => createLine(row)));
          setProfitShareMode(selectedTemplate.profitShareMode || 'percent');
          setProfitShareValue(selectedTemplate.profitShareValue ?? '');
          setTemplateError(null);
        } catch (error) { setTemplateError(error.message); return; }
		setDocumentDraft(null);
		prepareSource("template", selectedTemplate.name ?? selectedTemplate.templateName ?? "Template");
	};
	const draftBlocker = getCrdrCurrencyBlocker(documentDraft);

	const lookupDocumentShipment = async (draft) => {
		if (getCrdrShipmentQueries(draft.referenceNumber, draft).length) {
			await lookupShipment(draft.referenceNumber?.trim() || "", draft);
		} else if (!hasShipment) setRefLookupError("No shipment reference or bill number was found on the note. Search manually.");
	};

	const extractDocument = async () => {
		if (!extractionEnabled || !documentFile || extractingDocument || refSearching || saveLoading) return;
		setDocumentError(null);
		setDocumentDraft(null);
		setDocumentApplied(false);
		setExtractingDocument(true);
		try {
			const controller = new AbortController();
			let draft = await extractCrdrDocument(documentFile, controller.signal);
			draft = await reconciliationPrompt.reviewCorrection(draft, controller.signal, documentFile.name);
			draft = await requestMapping(draft, controller.signal, documentFile.name);
			setDocumentDraft(draft);
			if (!isPrepared) {
				if (!getCrdrCurrencyBlocker(draft)) {
					fillDocument(draft);
					await Promise.all([lookupDocumentShipment(draft), fillPrintedAgent(draft.agentName, draft.agentMapping)]);
				} else await lookupDocumentShipment(draft);
			}
		} catch (err) {
			setDocumentError(getErrorMessage(err, "Unable to extract the note."));
		} finally {
			setExtractingDocument(false);
		}
	};

	const fillDocument = (draft) => {
		const issueDate = parseDocumentDate(draft.invoiceDate);
		const payment = getCrdrPaymentTerms(issueDate, { dueDate: parseDocumentDate(draft.dueDate) });
		setInvoiceDate(issueDate);
		setDueDate(payment.dueDate);
		setNetTerm(payment.term);
		setItems(draft.lines.map((line) => createLine(line)));
		agentEdited.current = false;
		setAgent(draft.agentName?.trim() || "");
		setAgentId(null);
		setAgentIssue("");
		prepareSource("import", draft.noteNumber || documentFile?.name || "Imported note", {
			houseBill: draft.hblNumber, agentName: draft.agentName?.trim(), printedNetAmount: draft.printedNetAmount, profitShare: draft.profitShare, reconciliation: draft.reconciliation, postingDirection: draft.postingDirection,
		});
		setDocumentApplied(true);
	};

	const fillPrintedAgent = async (name, mapping) => {
		const match = await resolveCrdrPrintedAgent(name, searchAgentCompaniesByName, undefined, mapping ? async () => mapping : resolveCrdrAgentMapping);
		setAgentMapping(match.mapping ?? null);
		setMappingNotice('');
		if (agentEdited.current) return;
		setAgent(match.agent);
		setAgentId(match.agentId);
		setAgentIssue(match.issue);
	};

	// Reload the durable issuer mapping when opening a note from the batch.
	const initialIssuer = initialData.documentApplied ? initialData.documentDraft?.agentName : null;
	useEffect(() => {
		if (!initialIssuer) return;
		const controller = new AbortController();
		void resolveCrdrPrintedAgent(initialIssuer, searchAgentCompaniesByName, controller.signal, resolveCrdrAgentMapping)
			.then((match) => {
				if (controller.signal.aborted) return;
				setAgentMapping(match.mapping ?? null);
				if (!agentEdited.current) {
					setAgent(match.agent); setAgentId(match.agentId); setAgentIssue(match.issue);
				}
			}).catch(() => {});
		return () => controller.abort();
	}, [initialIssuer]);

	const retryAgentMapping = async () => {
		setMappingLoading(true); setMappingError('');
		try { await fillPrintedAgent(preparedSource?.agentName || documentDraft?.agentName); }
		finally { setMappingLoading(false); }
	};

	const saveAgentMapping = async () => {
		if (!agentMapping?.id || !agentId || mappingLoading) return;
		setMappingLoading(true); setMappingError(''); setMappingNotice('');
		try {
			const saved = await saveCrdrAgentMapping(agentMapping.id, Number(agentId));
			setAgentMapping(saved); setAgent(saved.plusAgentName); setAgentId(saved.plusAgentId); setAgentIssue('');
			setMappingNotice(`Saved mapping: ${saved.agentName} → ${saved.plusAgentName}. Future extractions will use this PLUS agent.`);
		} catch (error) { setMappingError(getErrorMessage(error, 'Could not save the agent mapping.')); }
		finally { setMappingLoading(false); }
	};

	const applyDocument = async () => {
		if (!documentDraft || draftBlocker || saveLoading || extractingDocument || refSearching) return;
		setExtractingDocument(true);
		fillDocument(documentDraft);
		try {
			await Promise.all([lookupDocumentShipment(documentDraft), fillPrintedAgent(documentDraft.agentName)]);
		} finally {
			setExtractingDocument(false);
		}
	};

	const discardPreparedCharges = () => {
		setPreparedSource(null);
		setItems([createLine({ id: "seed-0" })]);
		const payment = getCrdrPaymentTerms(invoiceDate);
		setDueDate(payment.dueDate);
		setNetTerm(payment.term);
		setSaveSuccess(null);
		setSaveError(null);
		setDocumentApplied(false);
	};

	const enterManually = () => {
		if (saveLoading || extractingDocument || refSearching) return;
		setItems([createLine({ id: "seed-0" })]);
		const today = new Date();
		const payment = getCrdrPaymentTerms(today);
		setInvoiceDate(today);
		setDueDate(payment.dueDate);
		setNetTerm(payment.term);
		setDocumentDraft(null);
		prepareSource("manual", "Manual entry");
	};

	const selectedShipment = { hasShipment, reference: resolvedReference, bill: selectedBL, isAir: isAirShipment };
	const agentReference = getCrdrAgentReference(agentReferenceOverride, hasShipment ? selectedBL : "");
	const reviewBlocker = getCrdrReconciliationIssue(preparedSource, items) || appliedProfitShareIssue || getCrdrContainerChargeIssue(items, containerCount, isOceanShipment, hblCount) || getCrdrCreateBlocker(preparedSource, {
		shipment: selectedShipment,
		agentId, invoiceDate, netAmount: settlement.total,
		hasCharge: items.some((line) => line.description.trim() && (toNumber(line.debit) || toNumber(line.credit))),
	});
	const isSaveDisabled = saveLoading || mappingLoading || extractingDocument || Boolean(reviewBlocker || saveSuccess);
	const showReviewBlocker = !refSearching && !extractingDocument && Boolean(reviewBlocker);
	const houseBillNotice = getCrdrHouseBillNotice(preparedSource, selectedShipment);
	const initialAmountIssue = getCrdrNetAmountIssue(initialData.preparedSource?.printedNetAmount,
		initialData.items?.reduce((sum, line) => sum + toNumber(line.debit) - toNumber(line.credit), 0));
	const createDescription = [
		showReviewBlocker && "crdr-create-blocker",
		houseBillNotice && "crdr-house-bill-notice",
	].filter(Boolean).join(" ") || undefined;
	const stepDetails = [
		documentApplied ? "Imported" : documentDraft ? "Review preview" : "Optional",
		hasShipment ? getCrdrBillLabel(refPayload, selectedBL) : isAirShipment ? "Select an airway bill" : "Select a B/L",
		isPrepared ? `${items.length} ${items.length === 1 ? "line" : "lines"}` : "Choose a source",
		saveSuccess ? "Created" : !isSaveDisabled ? "Ready to create" : "Review and save",
	];

	const goToStep = (step) => {
		if (saveLoading || activeStep === step) return;
		setActiveStep(step);
		requestAnimationFrame(() => {
			workspaceRef.current?.scrollIntoView({ block: "start" });
			document.getElementById(`crdr-stage-title-${step}`)?.focus({ preventScroll: true });
		});
	};

	return (
		<div className="create-invoice-page crdr-create-page" ref={workspaceRef}>
            {mappingPrompt && <CrdrAgentMappingDialog key={mappingPrompt.promptId} {...mappingPrompt} />}
            {reconciliationPrompt.dialog}
			<section className="panel invoice-hero">
				<div className="hero-copy">
					<p className="eyebrow">CRDR</p>
					<h2>{title}</h2>
					<p>{onPrepare ? "Review this note before it can be saved with the batch." : "Prepare and review a credit or debit note, one step at a time."}</p>
					{reviewIssue && reviewIssue !== initialData.agentIssue && reviewIssue !== initialAmountIssue &&
						<ReviewNotice>{reviewIssue}</ReviewNotice>}
					{!onPrepare && !onCancel && <Link className="btn outline" to="/crdr/batch">Create CR/DR Batch</Link>}
				</div>
			</section>

			<nav className="crdr-workbench" aria-label="CR/DR creation steps">
				<ol className="crdr-step-list">
					{workflowSteps.map((label, index) => (
						<li key={label}>
							<button type="button" className="crdr-step-button" onClick={() => goToStep(index + 1)}
								disabled={saveLoading} aria-current={activeStep === index + 1 ? "step" : undefined}
								aria-controls={`crdr-stage-${index + 1}`}>
								<span className="crdr-step-number">{index + 1}</span>
								<span className="crdr-step-label">
									<strong>{label}</strong><small title={stepDetails[index]}>{stepDetails[index]}</small>
								</span>
							</button>
						</li>
					))}
				</ol>
			</nav>

			<div id="crdr-stage-1" className="crdr-stage" hidden={activeStep !== 1}>
			<section className="panel crdr-source-panel">
				<header className="panel-heading">
					<div>
						<h3 id="crdr-stage-title-1" tabIndex={-1}>1. 3Plus AI</h3>
						<p>Extract your note and look up its shipment automatically.</p>
					</div>
				</header>
				<section className="crdr-source-card import-panel">
					{!extractionEnabled && <p>3Plus AI import is unavailable. Continue to shipment lookup to use a template or enter charges manually.</p>}
					{extractionEnabled && (
						<>
							<DocumentDropzone label="Credit/Debit Note file" file={documentFile}
								disabled={refSearching || extractingDocument || saveLoading || Boolean(initialFile)}
								onChange={(selected, validationError = null) => {
									setDocumentFile(selected);
									setDocumentDraft(null);
									setDocumentApplied(false);
									setDocumentError(validationError);
								}} />
							<button className="btn outline" type="button"
								disabled={!documentFile || refSearching || extractingDocument || saveLoading} onClick={extractDocument}>
								{extractingDocument ? refSearching ? "Looking up shipment…" : "Extracting…" : "Extract with 3Plus AI"}
							</button>
						</>
					)}
					{documentError && <div className="inline-error" role="alert">{documentError}</div>}
					{documentDraft && (
						<CrdrDocumentPreview draft={documentDraft} blocker={draftBlocker} applied={documentApplied}
							disabled={saveLoading} applyDisabled={extractingDocument || refSearching} hasCharges={isPrepared}
							onApply={applyDocument} onDismiss={() => setDocumentDraft(null)} />
					)}
				</section>
				<div className="crdr-stage-actions">
					<button type="button" className="btn ghost" onClick={internalCancel} disabled={saveLoading}>Cancel</button>
					<button type="button" className="btn primary" onClick={() => goToStep(2)} disabled={saveLoading}>
						{documentFile || isPrepared ? "Continue to shipment" : "Skip to shipment"}
					</button>
				</div>
			</section>
			</div>

			<div id="crdr-stage-2" className="crdr-stage" hidden={activeStep !== 2}>
			<section className="panel ref-panel">
				<header className="panel-heading">
					<div>
						<h3 id="crdr-stage-title-2" tabIndex={-1}>2. Shipment Lookup</h3>
						<p>{airImportEnabled
							? "Find an ocean or air import shipment by its PLUS reference or house or master bill."
							: "Confirm the extracted shipment, or search by PLUS reference, House B/L, or Master B/L."}</p>
					</div>
				</header>
				<form className="ref-grid" onSubmit={doRefSearch} autoComplete="off">
					<label className="field span-2">
						<span>{shipmentSearchLabel}</span>
						<div className="ref-input-row">
							<input
								className="input-control"
								placeholder="Enter reference or bill number"
								autoComplete="off"
								autoCorrect="off"
								autoCapitalize="off"
								spellCheck={false}
								value={refSearchTerm}
								disabled={refSearching || extractingDocument || saveLoading}
								onChange={(e) => handleRefChange(e.target.value)}
							/>
							<button className="btn primary" type="submit" disabled={refSearching || extractingDocument || saveLoading}>
								{refSearching ? "Searching…" : "Search"}
							</button>
						</div>
					</label>
					<label className="field">
						<span>{isAirShipment ? "Airway bill" : "B/L number"}</span>
						<select
							className="input-control"
							value={selectedBL || ""}
							disabled={refSearching || extractingDocument || saveLoading || !blList.length || resolvedReference !== refSearchTerm.trim()}
							onChange={(e) => handleBlChange(e.target.value)}
						>
							<option value="">{isAirShipment ? "Select airway bill" : "Select B/L"}</option>
							{blList.map((b) => (
								<option key={b} value={b}>
									{getCrdrBillLabel(refPayload, b)}
								</option>
							))}
						</select>
					</label>
				</form>
				{refLookupError && <div className="inline-error" role="alert">{refLookupError}</div>}
				{!refSearching && !refLookupError && resolvedReference && resolvedReference === refSearchTerm.trim() && blList.length > 0 && (
					<p role="status">{isAirShipment
						? hasShipment ? "Air import shipment and airway bill selected." : "Air import shipment found. Select a HAWB or MAWB."
						: hasShipment ? "Ocean import shipment and bill of lading selected." : "Ocean import shipment found. Select a bill of lading."}</p>
				)}
				<div className="crdr-stage-actions">
					<button type="button" className="btn ghost" onClick={() => goToStep(1)} disabled={saveLoading}>Back</button>
					<button type="button" className="btn primary" onClick={() => goToStep(3)} disabled={saveLoading}>Continue to charges</button>
				</div>
			</section>
			</div>

			<div id="crdr-stage-3" className="crdr-stage" hidden={activeStep !== 3}>
			<section className="panel crdr-source-panel">
				<header className="panel-heading">
					<div>
						<h3 id="crdr-stage-title-3" tabIndex={-1}>3. Prepare Charges</h3>
						<p>{isPrepared ? preparedSource.label : "Use a shipment template or enter charges manually."}</p>
					</div>
					{isPrepared && <button type="button" className="btn outline" disabled={saveLoading}
						aria-expanded={changeSourceOpen} aria-controls="crdr-charge-sources"
						onClick={() => setChangeSourceOpen((open) => !open)}>
						{changeSourceOpen ? "Hide charge sources" : "Change charge source"}
					</button>}
				</header>
				<div id="crdr-charge-sources" className="crdr-source-grid" hidden={isPrepared && !changeSourceOpen}>
					<section className="crdr-source-card">
						<h4>Populate from Template</h4>
						<p>Use a template for the shipment's agent when one is available.</p>
						<label className="field">
							<span>Credit/Debit template</span>
							<select className="input-control" value={templateKey} onChange={(event) => setTemplateKey(event.target.value)}
								disabled={!hasShipment || templateLoading || !templateOptions.length || saveLoading}>
								<option value="">{templateLoading ? "Loading templates..." : templateOptions.length ? "Select template" : "No templates available"}</option>
								{templateOptions.map((template, index) => {
									const key = getTemplateOptionKey(template, index);
									return <option key={key} value={key}>{template.name ?? template.templateName ?? `Template ${index + 1}`}</option>;
								})}
							</select>
						</label>
						<button className="btn outline" type="button"
							disabled={!hasShipment || !selectedTemplate || templateLoading || extractingDocument || saveLoading} onClick={populateTemplate}>
							{isPrepared ? "Replace Charges with Template" : "Populate Template"}
						</button>
						{templateError && <div className="inline-error" role="alert">{templateError}</div>}
					</section>
					<section className="crdr-source-card">
						<h4>Manual Entry</h4>
						<p>Start with a blank charge line and enter each debit or credit amount yourself.</p>
						<button className="btn outline" type="button" onClick={enterManually}
							disabled={refSearching || extractingDocument || saveLoading || preparedSource?.kind === "manual"}>
							{isPrepared && preparedSource.kind !== "manual" ? "Replace Charges with Manual Entry" : "Enter Manually"}
						</button>
					</section>
				</div>
			</section>

			{isPrepared && <section className="panel line-panel">
				<header className="panel-heading">
					<div>
						<h3>Review Charges</h3>
						<p>Check the debit and credit lines before creating the invoice.</p>
						{isOceanShipment && <p className="crdr-container-summary" role="status">
							{containerCount !== null
								? <><strong>{containerCount} {containerCount === 1 ? "container" : "containers"} on selected B/L</strong>
									{containerCounts.master !== containerCount && <> · {containerCounts.master} on the master shipment</>}
									{containerCount > 0 ? " · Check Per container to multiply the entered rates." : " · Per-container charges are unavailable."}</>
								: containerCounts.master !== null
									? <><strong>{containerCounts.master} on the master shipment</strong> · Select a B/L to enable per-container charges.</>
									: "Container counts are unavailable for this shipment."}
						</p>}
                        {isOceanShipment && <p className="crdr-container-summary">HBL multiplier: {hblCount ?? "Select a B/L"}. Uses all linked HBLs on this shipment.</p>}
					</div>
					<div style={{ display: "flex", gap: "0.5rem" }}>
						<button type="button" className="btn outline" onClick={addItem}>
							+ Add line
						</button>
					</div>
				</header>

				{preparedSource?.postingDirection==='opposite'&&<p role="status">All charge lines below use PLUS posting sides: received debit → PLUS credit, received credit → PLUS debit. The correction line is reversed too.</p>}
				<div className="line-table-wrapper" role="region" aria-label="Credit and debit charge lines" tabIndex={0}>
					<table className={`line-table${isOceanShipment ? " crdr-container-charge-table" : ""}`}>
						<thead>
							<tr>
								<th>Description</th>
								<th>PLUS Debit</th>
								<th>PLUS Credit</th>
								{isOceanShipment && <th scope="col" className="crdr-container-column">Per container</th>}
                                {isOceanShipment && <th scope="col" className="crdr-container-column">Per HBL</th>}
								<th className="crdr-container-column">Profit share</th>
                                <th>Amount</th>
							</tr>
						</thead>
						<tbody>
							{items.map((it, index) => {
								const amounts = getCrdrChargeAmounts(it, containerCount, hblCount);
								const multiplied = (it.perContainer && containerCount > 0) || (it.perHbl && hblCount > 0);
								return <tr key={it.id}>
									<td>
										<input
											aria-label={`Description, line ${index + 1}`}
											value={it.description}
											onChange={(e) =>
												updateItem(it.id, "description", e.target.value)
											}
											placeholder="Description"
										/>
									</td>
									<td>
										<ChargeAmountInput disabled={saveLoading || Boolean(it.profitShareCalculation)} basis={it.perHbl ? "HBL" : "container"} label="Debit" line={index + 1} value={it.debit}
											extended={multiplied ? amounts.debit : null}
											onChange={(value) => updateItem(it.id, "debit", value)} />
									</td>
									<td>
										<ChargeAmountInput disabled={saveLoading || Boolean(it.profitShareCalculation)} basis={it.perHbl ? "HBL" : "container"} label="Credit" line={index + 1} value={it.credit}
											extended={multiplied ? amounts.credit : null}
											onChange={(value) => updateItem(it.id, "credit", value)} />
									</td>
									{isOceanShipment && <td className="crdr-container-column">
										<label className="crdr-container-toggle">
											<input type="checkbox" checked={it.perContainer}
												aria-label={`Multiply line ${index + 1} by the number of containers`}
												disabled={saveLoading || Boolean(it.profitShareCalculation) || (!it.perContainer && !(containerCount > 0))}
												onChange={(e) => updateItem(it.id, "perContainer", e.target.checked)} />
											{it.perContainer && containerCount > 0 && <span>×{containerCount}</span>}
										</label>
									</td>}
                                    {isOceanShipment && <td className="crdr-container-column"><label className="crdr-container-toggle">
                                      <input type="checkbox" checked={it.perHbl} aria-label={`Multiply line ${index + 1} by the number of HBLs`}
                                        disabled={saveLoading || Boolean(it.profitShareCalculation) || (!it.perHbl && !(hblCount > 0))} onChange={(e) => updateItem(it.id, 'perHbl', e.target.checked)} />
                                      {it.perHbl && hblCount > 0 && <span>×{hblCount}</span>}
                                    </label></td>}
                                    <td className="crdr-container-column"><label className="crdr-container-toggle">
                                      <input type="checkbox" checked={it.isProfitShare} aria-label={`Profit share, line ${index + 1}`}
                                        disabled={saveLoading || Boolean(it.profitShareCalculation)} onChange={(e) => updateItem(it.id, 'isProfitShare', e.target.checked)} />
                                    </label></td>
									<td className="right">
										<div
											style={{
												display: "flex",
												alignItems: "center",
												gap: "0.5rem",
												justifyContent: "flex-end",
											}}
										>
											<span className={multiplied ? "crdr-charge-extended" : undefined}>{amounts.net.toFixed(2)}</span>
											<button
												type="button"
												className="btn danger ghost"
												onClick={() => removeItem(it.id)}
												disabled={items.length === 1}
												title={
													items.length === 1
														? "At least one line item is required"
														: "Remove this line"
												}
											>
												Remove
											</button>
										</div>
									</td>
								</tr>;
							})}
						</tbody>
					</table>
				</div>

                <div className="crdr-profit-calculator">
                  <h4>Calculate profit share</h4>
                  <p>Percentage uses credit − debit from checked lines, including Per container / Per HBL quantities. Positive = debit; negative = credit.</p>
                  <div className="crdr-profit-calculator-fields">
                    <label className="field"><span>Method</span><select value={profitShareMode} disabled={saveLoading} onChange={(e) => setProfitShareMode(e.target.value)}>
                      <option value="percent">Percentage</option><option value="fixed">Fixed dollar amount</option>
                    </select></label>
                    <label className="field"><span>{profitShareMode === 'percent' ? 'Percentage (%)' : 'Amount ($): + debit / − credit'}</span>
                      <input type="number" step="0.01" value={profitShareValue} disabled={saveLoading} onChange={(e) => setProfitShareValue(e.target.value)} /></label>
                    <label className="field"><span>Profit share row</span><select disabled={saveLoading||Boolean(appliedProfitShare)} value={items.find(line=>line.isProfitShareDestination)?.id||''} onChange={e=>setItems(current=>current.map(line=>({...line,isProfitShareDestination:line.id===e.target.value})))}><option value="">Add as last row (default)</option>{items.map((line,index)=><option key={line.id} value={line.id}>Line {index+1}: {line.description||'Untitled charge'}</option>)}</select><small>The result replaces the selected row’s amount. No selection adds a last row. Remove an applied calculation before choosing another row.</small></label>
                    <button type="button" className="btn outline" onClick={applyProfitShare} disabled={saveLoading || Boolean(profitSharePreview.issue) || !profitSharePreview.amount}>
                      {appliedProfitShare ? 'Update profit share' : 'Apply profit share'}</button>
                  </div>
                  <p role="status">{profitSharePreview.issue || `Base: $${profitSharePreview.base.toFixed(2)} · ${profitSharePreview.amount >= 0 ? 'Debit' : 'Credit'}: $${Math.abs(profitSharePreview.amount).toFixed(2)}`}</p>
                  {appliedProfitShare && <p>Applied: {appliedProfitShare.profitShareCalculation.mode === 'percent' ? `${appliedProfitShare.profitShareCalculation.value}%` : `$${appliedProfitShare.profitShareCalculation.value}`}. The profit-share line recalculates when checked charges or shipment quantities change.</p>}
                </div>
				<div className="line-footer">
					<div className="line-metrics" />
					<div className="subtotal-card">
						<p>Total</p>
						<strong>${subtotal.toFixed(2)}</strong>
					</div>
				</div>
			</section>}
			<div className="crdr-stage-actions">
				<button type="button" className="btn ghost" onClick={() => goToStep(2)} disabled={saveLoading}>Back</button>
				<button type="button" className="btn primary" onClick={() => goToStep(4)} disabled={saveLoading}>Review invoice</button>
			</div>
			</div>

			<div id="crdr-stage-4" className="crdr-stage" hidden={activeStep !== 4}>
			{activeStep === 4 && <>
			<section className="panel ref-panel">
				<header className="panel-heading">
					<div>
						<h3 id="crdr-stage-title-4" tabIndex={-1}>{onPrepare ? "4. Review batch note" : "4. Create CR/DR Invoice"}</h3>
						<p>{isPrepared
							? "Confirm the shipment, agent, and dates before saving."
							: "Import a note, populate a template, or enter charges manually to review the invoice."}</p>
					</div>
					{isPrepared && <button className="btn outline" type="button" disabled={saveLoading || extractingDocument} onClick={discardPreparedCharges}>Clear Charges</button>}
				</header>
				{isPrepared ? <dl className="crdr-review-summary">
					<div><dt>{isAirShipment ? "Air import shipment" : "Shipment"}</dt>
						<dd>{hasShipment ? `${resolvedReference} / ${getCrdrBillLabel(refPayload, selectedBL)}` : "Not selected"}
							{containerCount !== null && <> · {containerCount} {containerCount === 1 ? "container" : "containers"}</>}</dd>
					</div>
					<div><dt>Charges</dt><dd>{items.length} {items.length === 1 ? "line" : "lines"}</dd></div>
					<div><dt>Net total</dt><dd>{new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" }).format(settlement.total)}</dd></div>
				</dl> : <button className="btn ghost" type="button" onClick={() => goToStep(3)}>Back to charges</button>}
				{isPrepared && settlement.adjustment && <section className="crdr-profit-share" aria-labelledby="crdr-profit-share-title">
					<h4 id="crdr-profit-share-title">Profit share reconciliation</h4>
					<p>Charge net <strong>${subtotal.toFixed(2)}</strong> {settlement.adjustment.amount < 0 ? '-' : '+'} profit share
						 <strong> ${Math.abs(settlement.adjustment.amount).toFixed(2)}</strong> = printed balance
						 <strong> ${preparedSource.printedNetAmount.toFixed(2)}</strong>.</p>
					<p>Profit share applied automatically as a separate settlement adjustment line.</p>
				</section>}
			</section>

			{isPrepared && <section className="panel header-panel">
				<div className="panel-heading">
					<div>
						<h3>Header</h3>
						<p>Confirm the agent, reference, and invoice dates.</p>
					</div>
					<button
						type="button"
						className="btn outline"
						onClick={handleAutoPopulateHeader}
					>
						Fill Header Defaults
					</button>
				</div>

				<div className="form-grid">
					<CrdrAgentAutocomplete value={agent} companyId={agentId} issue={agentIssue}
						disabled={saveLoading || mappingLoading} onChange={handleAgentChange} onSelect={selectAgent} />
					{preparedSource?.kind === 'import' && preparedSource.agentName && <div className="field span-2 crdr-agent-mapping">
						<strong>Note issuer: {preparedSource.agentName}</strong>
						<p>{agentMapping?.plusAgentId
							? `Saved PLUS mapping: ${agentMapping.plusAgentName} (#${agentMapping.plusAgentId}).`
							: 'Select the correct PLUS agent above, then save its mapping for future notes.'}</p>
						{agentMapping?.id ? <button type="button" className="btn outline" onClick={saveAgentMapping}
							disabled={saveLoading || mappingLoading || !agentId || (Number(agentMapping.plusAgentId) === Number(agentId))}>
							{mappingLoading ? 'Saving mapping...' : 'Save agent mapping'}</button>
							: <button type="button" className="btn outline" disabled={mappingLoading || saveLoading}
								onClick={retryAgentMapping}>{mappingLoading ? 'Looking up mapping...' : 'Retry agent mapping lookup'}</button>}
						{mappingNotice && <p role="status">{mappingNotice}</p>}
						{mappingError && <p className="inline-error" role="alert">{mappingError}</p>}
					</div>}

					<div className="field">
						<label htmlFor="crdr-agent-reference">Agent Reference #</label>
						<input id="crdr-agent-reference" className="input-control" type="text" maxLength={40}
							value={agentReference} disabled={saveLoading}
							onChange={(e) => setAgentReferenceOverride(e.target.value)} />
						{agentReferenceOverride !== null && hasShipment && <button type="button" className="crdr-reference-reset"
							disabled={saveLoading} onClick={() => setAgentReferenceOverride(null)}>Use selected B/L</button>}
					</div>

					<div className="field">
						<label>Invoice Post Date</label>
						<DatePicker
							className="input-control"
							selected={invoicePostDate}
							onChange={(d) => setInvoicePostDate(d)}
							dateFormat="yyyy-MM-dd"
							popperContainer={DatePickerPopperContainer}
							popperClassName="datepicker-popper-portal"
						/>
					</div>

					<div className="field">
						<label>Invoice Date</label>
						<DatePicker
							className="input-control"
							selected={invoiceDate}
							onChange={(d) => {
								setInvoiceDate(d);
								const payment = getCrdrPaymentTerms(d, { term: netTerm });
								setDueDate(payment.dueDate);
								setNetTerm(payment.term);
							}}
							dateFormat="yyyy-MM-dd"
							popperContainer={DatePickerPopperContainer}
							popperClassName="datepicker-popper-portal"
						/>
					</div>

					<div className="field">
						<label>Term (days)</label>
						<input
							type="number"
							className="input-control"
							value={netTerm}
							min={0}
							onChange={(e) => {
								const raw = e.target.value;
								if (raw === "") {
									setNetTerm("");
									setDueDate(null);
									return;
								}
								const value = Number(raw);
								if (!Number.isInteger(value) || value < 0) return;
								const payment = getCrdrPaymentTerms(invoiceDate, { term: value });
								setNetTerm(payment.term);
								setDueDate(payment.dueDate);
							}}
						/>
					</div>

					<div className="field">
						<label>Due Date</label>
						<DatePicker
							className="input-control"
							selected={dueDate}
							onChange={(d) => {
								const payment = getCrdrPaymentTerms(invoiceDate, { dueDate: d });
								setDueDate(payment.dueDate);
								setNetTerm(payment.term);
							}}
							minDate={invoiceDate ?? undefined}
							dateFormat="yyyy-MM-dd"
							popperContainer={DatePickerPopperContainer}
							popperClassName="datepicker-popper-portal"
						/>
					</div>

				</div>

				{showReviewBlocker && <ReviewNotice id="crdr-create-blocker">{reviewBlocker}</ReviewNotice>}
				{houseBillNotice && <ReviewNotice id="crdr-house-bill-notice">{houseBillNotice}</ReviewNotice>}
				<div className="action-row">
					<button type="button" className="btn ghost" onClick={() => goToStep(3)} disabled={saveLoading}>Back to charges</button>
					<button type="button" className="btn ghost" onClick={internalCancel}>
						Cancel
					</button>
					<button
						className="btn primary"
						type="button"
						onClick={handleSave}
						disabled={isSaveDisabled}
						aria-describedby={createDescription}
					>
						{onPrepare ? "Mark ready for batch" : saveLoading ? "Creating..." : "Create CR/DR Invoice"}
					</button>
				</div>
				{saveError && <div className="inline-error">{saveError}</div>}
				{saveSuccess && <div className="crdr-save-receipt">
					<div className="inline-success" role="status">{saveSuccess}</div>
					<CrdrPrintButton report={printReport} />
				</div>}
			</section>}
			</>}
			</div>
		</div>
	);
}

export default CreateCrdr;

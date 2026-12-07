import CrdrTemplateProfitShareSettings from './components/CrdrTemplateProfitShareSettings'
import {getCrdrTemplateProfitShareIssue} from './crdrTemplateProfitShare'
import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
import CrdrTemplateHeading from './components/CrdrTemplateHeading'
import CrdrTemplateTotals from './components/CrdrTemplateTotals'
import React, { useMemo, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import "./EditCrdrTemplate.css";
import './CrdrTemplateWorkspace.css'
import { updateCrdrTemplate } from "./api/ListCrdrTemplate";

const toNumberOrZero = (value) => {
	const n = Number(value);
	return Number.isFinite(n) ? n : 0;
};

const toValidDetailId = (value) => {
	const n = Number(value);
	return Number.isFinite(n) && n > 0 ? n : undefined;
};

const createDetailRow = (overrides = {}) => ({
	id: overrides.id ?? `row-${Date.now()}-${Math.random().toString(16).slice(2)}`,
	detailId: overrides.detailId ?? null,
	description: overrides.description ?? "",
	debit: overrides.debit ?? 0,
	credit: overrides.credit ?? 0,
  perContainer: overrides.perContainer === true,
            perHbl: overrides.perHbl === true,
  isProfitShare: isCrdrProfitShare(overrides),
  isProfitShareDestination: overrides.isProfitShareDestination === true,
});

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
		const message = data.message || data.error || data.title || data.detail || data.msg;
		if (typeof message === "string" && message.trim()) return message.trim();
	}
	if (typeof err?.message === "string" && err.message.trim()) return err.message;
	return fallback;
};

function EditCrdrTemplate({ template, onCancel }) {
	const navigate = useNavigate();
	const location = useLocation();
	const templateFromState = location?.state?.template;
	const headerIdFromState = location?.state?.headerId;

	const seed = useMemo(() => {
		const source = template ?? templateFromState ?? {};
		return {
			headerId: source.headerId ?? headerIdFromState ?? null,
            expectedVersion: source.expectedVersion ?? location?.state?.expectedVersion ?? null,
            isDefault: source.isDefault ?? false,
			userName: source.userName ?? "POM",
			templateName:
				source.templateName ?? source.name ?? source.Name ?? "",
			freightType: source.freightType ?? "",
			agent: source.agent ?? 0,
			agentName: source.agentName ?? "",
			term: source.term ?? 0,
            profitShareMode: source.profitShareMode ?? '',
            profitShareValue: source.profitShareValue ?? '',
			details:
				Array.isArray(source.details) && source.details.length
					? source.details.map((row, idx) =>
							createDetailRow({ ...row, id: row.id ?? `seed-${idx}` })
						)
					: [createDetailRow({ id: "seed-0" })],
		};
	}, [template, templateFromState, headerIdFromState]);

	const [form, setForm] = useState(seed);
	const [saving, setSaving] = useState(false);
	const [error, setError] = useState(null);
	const [success, setSuccess] = useState(null);

	const updateHeader = (field, value) => {
		setForm((prev) => ({ ...prev, [field]: value, ...(value && field === 'perHbl' ? { perContainer: false } : value && field === 'perContainer' ? { perHbl: false } : {}) }));
	};

	const updateDetail = (index, field, value) => {
		setForm((prev) => {
			const next = Array.isArray(prev.details) ? [...prev.details] : [];
			next[index] = { ...(next[index] || {}), [field]: value, ...(value && field === 'perHbl' ? { perContainer: false } : value && field === 'perContainer' ? { perHbl: false } : {}) };
			return { ...prev, details: next };
		});
	};

	const addLine = () => {
		setForm((prev) => ({
			...prev,
			details: [...(prev.details || []), createDetailRow()],
		}));
	};

	const addLineIfLast = (index) => {
		setForm((prev) => {
			const next = Array.isArray(prev.details) ? [...prev.details] : [];
			if (index !== next.length - 1) return prev;
			const last = next[index] || {};
			const hasValue =
				String(last.description || "").trim() ||
				toNumberOrZero(last.debit) ||
				toNumberOrZero(last.credit);
			if (!hasValue) return prev;
			next.push(createDetailRow());
			return { ...prev, details: next };
		});
	};

	const removeLine = (index) => {
		setForm((prev) => {
			const next = Array.isArray(prev.details) ? [...prev.details] : [];
			next.splice(index, 1);
			return { ...prev, details: next.length ? next : [createDetailRow()] };
		});
	};

	const submit = async () => {
		setError(null);
		setSuccess(null);

		if (!form.headerId) {
			setError("Header ID is required for update.");
			return;
		}
		if (!form.userName) {
			setError("User name is required.");
			return;
		}
		if (!form.freightType) {
			setError("Freight type is required.");
			return;
		}

        const profitIssue = getCrdrTemplateProfitShareIssue(form);
        if (profitIssue) { setError(profitIssue); return; }
		setSaving(true);
		try {
			const payload = {
				headerId: form.headerId,
                expectedVersion: form.expectedVersion,
                isDefault: form.isDefault,
				userName: String(form.userName || "").trim(),
				name: String(form.templateName || "").trim(),
				freightType: String(form.freightType || "").trim(),
				agent: toNumberOrZero(form.agent),
				agentName: String(form.agentName || "").trim(),
				term: toNumberOrZero(form.term),
                profitShareMode: form.profitShareMode || null,
                profitShareValue: form.profitShareMode ? Number(form.profitShareValue) : null,
				details: (form.details || [])
					.map((d) => ({
						detailId: toValidDetailId(d.detailId ?? d.id),
						code: "",
						description: String(d.description || "").trim(),
						revenue: 0,
						cost: 0,
						ppcc: "",
						debit: toNumberOrZero(d.debit),
						credit: toNumberOrZero(d.credit),
        perContainer: d.perContainer === true,
            perHbl: d.perHbl === true,
        isProfitShare: isCrdrProfitShare(d),
        isProfitShareDestination: d.isProfitShareDestination === true,
						pShare: d.isProfitShare ? "1" : "0",
						pShareField: "0",
					}))
					.filter((d) => d.isProfitShareDestination || !(toNumberOrZero(d.debit) === 0 && toNumberOrZero(d.credit) === 0)),
			};

			const response = await updateCrdrTemplate(payload);
			if (response?.success === false) {
				throw new Error(response?.message || "Failed to update CRDR template");
			}

			setSuccess(response?.message || "Template updated successfully.");
			if (typeof onCancel === "function") onCancel();
			else navigate("/crdr-templates");
		} catch (err) {
			setError(getErrorMessage(err, "Failed to update CRDR template"));
		} finally {
			setSaving(false);
		}
	};

	const cancel = () => {
		if (typeof onCancel === "function") return onCancel();
		navigate("/crdr-templates");
	};

	return (
		<div className="edit-crdr-template-page crdr-template-workspace">
			<button type="button" className="template-back" onClick={cancel} disabled={saving}>← Back to templates</button>
      <CrdrTemplateHeading title="Edit CR/DR template" subtitle="Update the agent and default charge lines." />

			<section className="panel">
				<h3 style={{ marginTop: 0 }}>Template details</h3>
				{error && <div className="error-row">{error}</div>}
				{success && <div className="success-row">{success}</div>}
				<div className="form-grid">
					<label className="field">
						<span>Header ID</span>
						<input value={form.headerId ?? ""} readOnly />
					</label>
					<label className="field">
						<span>User Name</span>
						<input
							value={form.userName}
							onChange={(e) => updateHeader("userName", e.target.value)}
						/>
					</label>
					<label className="field">
						<span>Freight Type</span>
						<input
							value={form.freightType}
							onChange={(e) => updateHeader("freightType", e.target.value)}
						/>
					</label>
					<label className="field">
						<span>Template Name</span>
						<input
							value={form.templateName ?? ""}
							onChange={(e) => updateHeader("templateName", e.target.value)}
							placeholder="Enter template name"
						/>
					</label>
					<label className="field">
						<span>Agent ID</span>
						<input
							type="number"
							value={form.agent}
							onChange={(e) => updateHeader("agent", e.target.value)}
						/>
					</label>
					<label className="field">
						<span>Agent Name</span>
						<input
							value={form.agentName}
							onChange={(e) => updateHeader("agentName", e.target.value)}
						/>
					</label>
					<label className="field">
						<span>Payment terms (days)</span>
						<input
							type="number"
							value={form.term}
							onChange={(e) => updateHeader("term", e.target.value)}
						/>
					</label>
				</div>
			</section>

			<section className="panel">
				<div className="details-header">
					<div>
						<h3 style={{ marginTop: 0 }}>Charge lines</h3>
						<p style={{ margin: 0, opacity: 0.7 }}>Choose Per container or Per HBL to apply shipment quantities when populated into a note.</p>
					</div>
					<button type="button" className="btn outline" onClick={addLine}>
						+ Add line
					</button>
				</div>

				<div className="table-wrapper">
					<table className="templates-table">
						<thead>
							<tr>
								<th style={{ width: "52px", textAlign: "center" }}>#</th>
								<th>Description</th>
								<th style={{ textAlign: "right" }}>Debit</th>
								<th style={{ textAlign: "right" }}>Credit</th>
								<th className="template-container-heading">Per container</th><th className="template-container-heading">Per HBL</th><th className="template-container-heading">Profit share</th>
								<th style={{ textAlign: "center" }}>Action</th>
							</tr>
						</thead>
						<tbody>
							{(form.details || []).map((row, idx) => (
								<tr key={row.id ?? idx}>
									<td style={{ textAlign: "center", color: "#64748b" }}>{idx + 1}</td>
									<td>
										<input
											aria-label={`Line ${idx + 1} description`}
                      value={row.description ?? ""}
											onChange={(e) => updateDetail(idx, "description", e.target.value)}
											onBlur={() => addLineIfLast(idx)}
										/>
									</td>
									<td>
										<input
											type="number"
											step="0.01" aria-label={`Line ${idx + 1} debit`}
                      value={row.debit ?? 0}
											onChange={(e) => updateDetail(idx, "debit", e.target.value)}
											onBlur={() => addLineIfLast(idx)}
										/>
									</td>
									<td>
										<input
											type="number"
											step="0.01" aria-label={`Line ${idx + 1} credit`}
                      value={row.credit ?? 0}
											onChange={(e) => updateDetail(idx, "credit", e.target.value)}
											onBlur={() => addLineIfLast(idx)}
										/>
									</td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} per container`}
                    checked={row.perContainer === true} onChange={(e) => updateDetail(idx, 'perContainer', e.target.checked)} /></td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} per HBL`}
                    checked={row.perHbl === true} onChange={(e) => updateDetail(idx, 'perHbl', e.target.checked)} /></td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} profit share`}
                    checked={row.isProfitShare === true} onChange={(e) => updateDetail(idx, 'isProfitShare', e.target.checked)} /></td>
									<td style={{ textAlign: "center" }}>
										<button
											type="button"
											className="btn danger"
											onClick={() => removeLine(idx)}
											disabled={(form.details || []).length <= 1}
										>
											Remove
										</button>
									</td>
								</tr>
							))}
						</tbody>
					</table>
					<p className="detail-hint">A new row is added automatically when you fill the last line.</p>
				</div>
			</section>

<CrdrTemplateProfitShareSettings details={form.details} onDestinationChange={index=>setForm(current=>({...current,details:current.details.map((row,i)=>({...row,isProfitShareDestination:i===index}))}))} mode={form.profitShareMode} value={form.profitShareValue} onChange={updateHeader} disabled={saving} />
      <CrdrTemplateTotals details={form.details} />
			<section className="panel action-row">
				<button type="button" className="btn ghost" onClick={cancel}>
					Cancel
				</button>
				<button type="button" className="btn primary" onClick={submit} disabled={saving}>
					{saving ? "Saving…" : "Update Template"}
				</button>
			</section>
		</div>
	);
}

export default EditCrdrTemplate;

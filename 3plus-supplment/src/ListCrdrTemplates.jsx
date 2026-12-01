import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
import BillingUserFilter from './components/BillingUserFilter'
import CrdrTemplateActionIcon from './components/CrdrTemplateActionIcon'
import { copyCrdrTemplate } from './crdrTemplateCopy'
import CrdrTemplateHeading from './components/CrdrTemplateHeading'
import React, { useCallback, useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useSelector } from "react-redux";
import "./ListCrdrTemplates.css";
import './CrdrTemplateWorkspace.css'
import { deleteCrdrTemplate, getCrdrTemplate } from "./api/ListCrdrTemplate";
import { selectAuth } from "./store/slices/authSlice";

const PAGE_SIZE = 10;

const describeRelativeTime = (moment) => {
  if (!moment) return "awaiting sync";
  const delta = Date.now() - moment.getTime();
  const abs = Math.abs(delta);
  const suffix = delta >= 0 ? "ago" : "from now";
  const seconds = Math.floor(abs / 1000);
  if (seconds < 60) return `${seconds}s ${suffix}`;
  const minutes = Math.floor(seconds / 60);
  if (minutes < 60) return `${minutes}m ${suffix}`;
  const hours = Math.floor(minutes / 60);
  if (hours < 24) return `${hours}h ${suffix}`;
  const days = Math.floor(hours / 24);
  return `${days}d ${suffix}`;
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
  if (typeof data === "string" && data.trim() && !/^\s*</.test(data)) return data.trim();
  if (data && typeof data === "object") {
    const message = data.message || data.error || data.title || data.detail || data.msg;
    if (typeof message === "string" && message.trim()) return message.trim();
  }
  if (typeof err?.message === "string" && err.message.trim()) return err.message;
  return fallback;
};

function ListCrdrTemplates() {
  const navigate = useNavigate();
  const { user } = useSelector(selectAuth);
  const [searchName, setSearchName] = useState("");
  const [searchAgentName, setSearchAgentName] = useState("");
  const [searchUserName, setSearchUserName] = useState("");
  const [lastQuery, setLastQuery] = useState(null);
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [expandedHeaderId, setExpandedHeaderId] = useState(null);
  const [lastRefresh, setLastRefresh] = useState(null);
  const [page, setPage] = useState(1);

  const loginUserName =
    user?.userId ??
    user?.userName ??
    user?.username ??
    user?.name ??
    user?.F_UserName ??
    "";

  const loadTemplates = useCallback(async ({ name, agentName, userName }) => {
    const nextQuery = {
      name: String(name ?? "").trim(),
      agentName: String(agentName ?? "").trim(),
      userName: String(userName ?? "").trim(),
    };

    if (!nextQuery.userName) {
      setError("Select or enter a user to search their templates.");
      setRows([]);
      setLastQuery(null);
      setPage(1);
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const list = await getCrdrTemplate(nextQuery);
      setRows(Array.isArray(list) ? list : []);
      setLastQuery(nextQuery);
      setLastRefresh(new Date());
      setPage(1);
      setExpandedHeaderId(null);
    } catch (err) {
      setError(getErrorMessage(err, "Failed to load CRDR templates"));
      setRows([]);
      setLastQuery(nextQuery);
      setPage(1);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    setSearchUserName(String(loginUserName));
    if (loginUserName) void loadTemplates({ name: '', agentName: '', userName: loginUserName });
  }, [loginUserName, loadTemplates]);

  const doSearch = (e) => {
    if (e && e.preventDefault) e.preventDefault();
    loadTemplates({
      name: searchName,
      agentName: searchAgentName,
      userName: searchUserName,
    });
  };

  const stats = useMemo(() => {
    if (!rows.length) {
      return {
        total: 0,
        uniqueAgents: 0,
        totalDetails: 0,
        topFreight: "Unspecified",
      };
    }

    const agentSet = new Set();
    let totalDetails = 0;
    const freightCounter = {};

    rows.forEach((row) => {
      if (row?.agentName) agentSet.add(String(row.agentName).toUpperCase());
      totalDetails += Array.isArray(row?.details) ? row.details.length : 0;
      const freight = row?.freightType || "Unspecified";
      freightCounter[freight] = (freightCounter[freight] || 0) + 1;
    });

    const topFreight =
      Object.entries(freightCounter)
        .sort((a, b) => b[1] - a[1])
        .map(([key]) => key)[0] || "Unspecified";

    return {
      total: rows.length,
      uniqueAgents: agentSet.size,
      totalDetails,
      topFreight,
    };
  }, [rows]);

  const totalPages = useMemo(() => Math.max(1, Math.ceil(rows.length / PAGE_SIZE)), [rows.length]);

  const pageRange = useMemo(() => {
    const total = rows.length;
    if (!total) return { start: 0, end: 0, total };
    const start = (page - 1) * PAGE_SIZE + 1;
    const end = Math.min(page * PAGE_SIZE, total);
    return { start, end, total };
  }, [rows.length, page]);

  const pagedRows = useMemo(() => {
    const startIndex = (page - 1) * PAGE_SIZE;
    return rows.slice(startIndex, startIndex + PAGE_SIZE);
  }, [rows, page]);

  const toggleExpanded = (headerId) => {
    setExpandedHeaderId((prev) => (String(prev) === String(headerId) ? null : headerId));
  };

  const handleEditTemplate = (row) => {
    if (!row) return;
    const template = {
      userName: row.userName ?? "POM",
      templateName: row.name ?? row.templateName ?? "",
      freightType: row.freightType ?? "",
      agent: row.agent ?? 0,
      agentName: row.agentName ?? "",
      term: row.term ?? 0,
      profitShareMode: row.profitShareMode ?? null,
      profitShareValue: row.profitShareValue ?? null,
      details: Array.isArray(row.details)
        ? row.details.map((det) => ({
            detailId: det?.detailId ?? null,
            description: det?.description ?? "",
            debit: det?.debit ?? 0,
            credit: det?.credit ?? 0,
            perContainer: det?.perContainer === true,
            perHbl: det?.perHbl === true,
            isProfitShare: isCrdrProfitShare(det),
          }))
        : [],
    };

    const headerId = row.headerId ?? null;
    navigate(`/crdr-templates/edit/${headerId ?? ""}`, {
      state: { template, headerId },
    });
  };

  const handleRemoveTemplate = async (row) => {
    const id = row?.headerId;
    if (!id) return;
    const ok = window.confirm(`Remove CRDR template ${row?.headerId ?? ""}?`);
    if (!ok) return;

    setError(null);
    try {
      const resp = await deleteCrdrTemplate(id);
      const payload = parseMaybeJson(resp);
      if (payload?.success === false || payload?.data === false) {
        throw new Error(payload?.message || "Failed to delete CRDR template");
      }
      setRows((prev) => prev.filter((item) => item?.headerId !== id));
      setExpandedHeaderId(null);
      setPage((current) => Math.max(1, Math.min(current, Math.ceil((rows.length - 1) / PAGE_SIZE))));
    } catch (err) {
      setError(getErrorMessage(err, "Failed to delete CRDR template"));
    }
  };

  return (
    <div className="templates-shell crdr-template-workspace crdr-template-library">
      <CrdrTemplateHeading title="CR/DR templates" subtitle="Reusable charges for your agents.">
        <button type="button" className="btn primary template-icon-action" title="New template" aria-label="New template" onClick={() => navigate("/crdr-templates/create")}><CrdrTemplateActionIcon name="add" /></button>
      </CrdrTemplateHeading>

      <section className="panel template-search">
        <form className="search-form crdr-search-row crdr-template-filters" onSubmit={doSearch}>
          <BillingUserFilter label="Operator" value={searchUserName} onChange={setSearchUserName} />
          <label className="field">
            <span>Template name</span>
            <input
              className="search-input"
              placeholder="Search template name"
              value={searchName}
              onChange={(e) => setSearchName(e.target.value)}
            />
          </label>
          <label className="field">
            <span>Agent name</span>
            <input
              className="search-input"
              placeholder="Search agent name"
              value={searchAgentName}
              onChange={(e) => setSearchAgentName(e.target.value)}
            />
          </label>
          <button type="submit" className="btn primary crdr-search-btn template-icon-action" title="Search templates" aria-label={loading ? "Searching templates" : "Search templates"} disabled={loading}>
            <CrdrTemplateActionIcon name="search" />
          </button>
          <button type="button" className="btn outline template-icon-action" title="Clear filters" aria-label="Clear filters" disabled={loading} onClick={() => {
            setSearchName(""); setSearchAgentName(""); setSearchUserName(String(loginUserName));
            loadTemplates({ name: "", agentName: "", userName: loginUserName });
          }}><CrdrTemplateActionIcon name="clear" /></button>
        </form>
      </section>

      <section className="panel table-panel">
        <header className="table-header">
          <div>
            <h3>Saved templates</h3>
            <p>
              {stats.total} template{stats.total === 1 ? "" : "s"}
              {rows.length > 0 ? ` • showing ${pageRange.start}-${pageRange.end} of ${pageRange.total}` : ""}
            </p>
          </div>
          {rows.length > PAGE_SIZE && (
            <div className="search-actions" aria-label="CRDR pages">
              <button
                type="button"
                className="btn outline pagination-btn"
                onClick={() => setPage(1)}
                disabled={page <= 1}
              >
                First
              </button>
              <button
                type="button"
                className="btn outline pagination-btn"
                onClick={() => setPage((prev) => Math.max(1, prev - 1))}
                disabled={page <= 1}
              >
                Prev
              </button>
              <span className="pagination-page" aria-live="polite">
                Page {page} / {totalPages}
              </span>
              <button
                type="button"
                className="btn outline pagination-btn"
                onClick={() => setPage((prev) => Math.min(totalPages, prev + 1))}
                disabled={page >= totalPages}
              >
                Next
              </button>
              <button
                type="button"
                className="btn outline pagination-btn"
                onClick={() => setPage(totalPages)}
                disabled={page >= totalPages}
              >
                Last
              </button>
            </div>
          )}
        </header>

        <div className={`table-wrapper ${loading ? "is-loading" : ""}`}>
          {error && <div className="error-row" role="alert">{error}</div>}
          {loading && <div className="empty-row" role="status">Loading templates…</div>}

          {!loading && !error && rows.length === 0 && (
            <div className="empty-row"><h3>No templates found</h3><p>Clear the filters or create a new template to get started.</p></div>
          )}

          {!loading && !error && rows.length > 0 && (
            <table className="templates-table">
              <thead>
                <tr>
                  <th>Template</th>
                  <th>User</th>
                  <th>Agent</th>
                  <th>Freight</th>
                  <th>Term</th>
                  <th>Lines</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {pagedRows.map((row) => {
                  const isOpen = String(expandedHeaderId) === String(row.headerId);
                  const details = Array.isArray(row.details) ? row.details : [];

                  return (
                    <React.Fragment key={row.headerId ?? `${row.name}-${row.agentName}-${row.userName}`}> 
                      <tr>
                        <td>{row.name || row.templateName || "-"}</td>
                        <td>{row.userName || "-"}</td>
                        <td>{row.agentName || "-"}</td>
                        <td>{row.freightType || "-"}</td>
                        <td>{row.term ?? "-"}</td>
                        <td>{details.length}</td>
                        <td style={{ textAlign: "right" }}>
                          <div style={{ display: "flex", gap: "0.5rem", justifyContent: "flex-end" }}>
                            <button
                              type="button"
                              className="btn outline template-icon-action"
                              title={isOpen ? "Hide charges" : "View charges"}
                              aria-label={isOpen ? "Hide charges" : "View charges"}
                              aria-expanded={isOpen}
                              onClick={() => toggleExpanded(row.headerId)}
                            >
                              <CrdrTemplateActionIcon name="view" />
                            </button>
                            <button
                              type="button"
                              className="btn outline template-icon-action" title="Edit template" aria-label="Edit template"
                              onClick={() => handleEditTemplate(row)}
                            >
                              <CrdrTemplateActionIcon name="edit" />
                            </button>
                            <button type="button" className="btn outline template-icon-action" title="Copy template" aria-label="Copy template" onClick={() => navigate('/crdr-templates/create', {
                              state: { template: copyCrdrTemplate(row), mode: 'copy' },
                            })}><CrdrTemplateActionIcon name="copy" /></button>
                            <button
                              type="button"
                              className="btn danger template-icon-action" title="Delete template" aria-label="Delete template"
                              onClick={() => handleRemoveTemplate(row)}
                            >
                              <CrdrTemplateActionIcon name="delete" />
                            </button>
                          </div>
                        </td>
                      </tr>

                      {isOpen && (
                        <tr>
                          <td colSpan={7} style={{ paddingTop: 0 }}>
                            <div className="detail-panel" style={{ padding: "1rem 0" }}>
                              <h4 style={{ margin: "0 0 0.75rem" }}>Charge lines</h4>
                              {details.length === 0 ? (
                                <div className="empty-row">No detail lines.</div>
                              ) : (
                                <table className="templates-table" style={{ margin: 0 }}>
                                  <thead>
                                    <tr>
                                      <th>Detail ID</th>
                                      <th>Description</th>
                                      <th>Debit</th>
                                      <th>Credit</th>
                                      <th>Per container</th><th>Per HBL</th><th>Profit share</th>
                                    </tr>
                                  </thead>
                                  <tbody>
                                    {details.map((det) => (
                                      <tr key={det.detailId ?? det.description}>
                                        <td>{det.detailId ?? "-"}</td>
                                        <td>{det.description || "-"}</td>
                                        <td>{det.debit ?? 0}</td>
                                        <td>{det.credit ?? 0}</td>
                                        <td>{det.perContainer ? "Yes" : "No"}</td><td>{det.perHbl ? "Yes" : "No"}</td><td>{isCrdrProfitShare(det) ? "Yes" : "No"}</td>
                                      </tr>
                                    ))}
                                  </tbody>
                                </table>
                              )}
                            </div>
                          </td>
                        </tr>
                      )}
                    </React.Fragment>
                  );
                })}
              </tbody>
            </table>
          )}
        </div>
      </section>
    </div>
  );
}

export default ListCrdrTemplates;

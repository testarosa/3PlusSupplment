import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
export function copyCrdrTemplate(source) {
  return {
    templateName: `${source.name || source.templateName || 'Template'} (copy)`,
    freightType: source.freightType ?? 'OI',
    agent: source.agent ?? 0,
    agentName: source.agentName ?? '',
    term: source.term ?? 0,
    profitShareMode: source.profitShareMode ?? null,
    profitShareValue: source.profitShareValue ?? null,
    isDefault: false,
    details: (source.details ?? []).map((line) => ({
      description: line.description ?? '',
      debit: line.debit ?? 0,
      credit: line.credit ?? 0,
      perContainer: line.perContainer === true,
            perHbl: line.perHbl === true,
      isProfitShare: isCrdrProfitShare(line),
      isProfitShareDestination: line.isProfitShareDestination === true,
    })),
  }
}

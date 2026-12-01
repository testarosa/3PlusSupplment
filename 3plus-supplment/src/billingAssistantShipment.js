import {getApShipmentOptions} from './apShipmentSelection.js'

export function assistantShipmentKey(draft){
 return [draft?.referenceNumber,draft?.hblNumber,draft?.mblNumber].map(value=>String(value||'').trim().toUpperCase()).join('|')
}
export function getAssistantCrdrShipmentOptions(match){
 const air=match?.refPayload?.airImport
 if(air)return air.bills.map(bill=>({id:`${bill.table}:${bill.id}:${bill.billNumber}`,bl:bill.billNumber,
  details:{houseBl:bill.table==='T_AIHMAIN'?bill.billNumber:null,masterBl:bill.table==='T_AIMMAIN'?bill.billNumber:null}}))
 return getApShipmentOptions(match?.refPayload,false)
}
export function applyAssistantShipment(draft,selection){
 return {...draft,referenceNumber:selection.reference,hblNumber:selection.shipment.details.houseBl||null,
  mblNumber:selection.shipment.details.masterBl||null}
}

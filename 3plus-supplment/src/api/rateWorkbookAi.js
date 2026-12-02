import axios from 'axios'
import {PORTAL_API_PATH} from './config'
export async function analyzeRateWorksheet(sheet,signal){
 if(!PORTAL_API_PATH)throw new Error('AI workbook analysis is available on the signed-in HTTPS portal.')
 if(!sheet.grid||sheet.grid.length>200)throw new Error('Select a worksheet with at most 200 rows for AI analysis.')
 const {data}=await axios.post(`${PORTAL_API_PATH}/rate-workbook-ai/analyze`,{file:sheet.file,sheet:sheet.sheet,grid:sheet.grid,formulas:sheet.formulas||{}},{signal,timeout:110000})
 return data
}

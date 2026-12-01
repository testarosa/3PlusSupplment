import axios from 'axios'
import { PORTAL_API_PATH } from './config'

export async function identifyCrdrInvoices(file, signal) {
  const response = await axios.post(`${PORTAL_API_PATH}/crdr-ai/split`, file, {
    headers: { 'Content-Type': file.type }, timeout: 100_000, signal,
  })
  return response.data
}

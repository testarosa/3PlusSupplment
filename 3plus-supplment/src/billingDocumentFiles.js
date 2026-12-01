export const invoiceFileLimit = 10 * 1024 * 1024
export const zipFileLimit = 50 * 1024 * 1024
export const invoiceTypes = { pdf: 'application/pdf', png: 'image/png', jpg: 'image/jpeg', jpeg: 'image/jpeg' }
export const invoiceAccept = [...new Set(Object.values(invoiceTypes)), '.pdf', '.png', '.jpg', '.jpeg'].join(',')
export const zipAccept = '.zip,application/zip,application/x-zip-compressed'

export function invoiceTypeFromName(name) {
  const extension = name.match(/\.([a-z]+)$/i)?.[1].toLowerCase()
  return Object.hasOwn(invoiceTypes, extension) ? invoiceTypes[extension] : undefined
}

export function isZipFile(file) {
  return /\.zip$/i.test(file.name) || ['application/zip', 'application/x-zip-compressed'].includes(file.type)
}

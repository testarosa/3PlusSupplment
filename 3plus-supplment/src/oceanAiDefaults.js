export const AI_DEFAULT_CONTAINER_SIZE='40HQ'
export const aiContainerSize=value=>!String(value??'').trim()||/^(40H|40HC|40HQ)$/i.test(String(value).trim())?AI_DEFAULT_CONTAINER_SIZE:String(value).trim()

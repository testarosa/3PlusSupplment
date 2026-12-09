import OceanLocationMapping from './OceanLocationMapping'
import {resolveOceanCompany,saveOceanCompanyMapping} from '../api/oceanInbound'
const save=({locationType,sourceName,plusPortId,expectedVersion})=>saveOceanCompanyMapping({companyType:locationType,sourceName,plusCompanyId:plusPortId,expectedVersion})
export default function OceanCompanyMapping({companyType,...props}){
 return <OceanLocationMapping {...props} company locationType={companyType} resolve={resolveOceanCompany} save={save}/>
}

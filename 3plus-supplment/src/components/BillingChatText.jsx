import {emphasizeChatText} from '../billingChatText'
export default function BillingChatText({text,terms}){return emphasizeChatText(text,terms).map((part,index)=>part.bold?<strong key={index}>{part.text}</strong>:part.text)}

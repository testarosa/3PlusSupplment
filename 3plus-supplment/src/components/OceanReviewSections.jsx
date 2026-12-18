import {useEffect,useRef,useState} from 'react'
import './OceanReviewSections.css'

export function ReviewNav({bill,sections}){
 const nav=useRef(null)
 const [active,setActive]=useState(0)
 useEffect(()=>{
  const bar=nav.current
  const headings=bar.parentElement.querySelectorAll('[data-review-section]')
  function track(){
   if(!bar.offsetWidth)return
   const edge=bar.getBoundingClientRect().bottom+30
   let index=0
   headings.forEach((heading,i)=>{if(heading.getBoundingClientRect().top<=edge)index=i})
   if(window.scrollY+window.innerHeight>=document.documentElement.scrollHeight-2){
    const focused=Array.from(headings).indexOf(document.activeElement)
    if(focused>index)index=focused
   }
   setActive(index)
  }
  track()
  const observer=new ResizeObserver(track)
  observer.observe(bar)
  window.addEventListener('scroll',track,{passive:true})
  window.addEventListener('resize',track)
  return ()=>{observer.disconnect();window.removeEventListener('scroll',track);window.removeEventListener('resize',track)}
 },[bill,sections.length])
 function jump(index){
  const target=nav.current.parentElement.querySelectorAll('[data-review-section]')[index]
  setActive(index)
  target?.focus({preventScroll:true})
  target?.scrollIntoView({block:'start'})
 }
 return <nav className="oi-review-nav" ref={nav} aria-label={'Review sections for '+bill}>
  <strong>{bill}</strong>
  <div>{sections.map((label,i)=><button key={label} type="button" aria-current={i===active?'location':undefined} onClick={()=>jump(i)}>{label}</button>)}</div>
 </nav>
}

export function ReviewHeading({number,children}){
 return <h4 className="oi-review-heading" data-review-section="" tabIndex={-1}>
  <span aria-hidden="true">{String(number).padStart(2,'0')}</span>{children}
 </h4>
}

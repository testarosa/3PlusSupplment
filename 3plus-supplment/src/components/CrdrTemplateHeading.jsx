export default function CrdrTemplateHeading({ title, subtitle, children }) {
  return <header className="crdr-template-heading">
    <div className="crdr-template-heading-copy"><h2>{title}</h2><p>{subtitle}</p></div>
    {children && <div className="crdr-template-heading-actions">{children}</div>}
  </header>
}

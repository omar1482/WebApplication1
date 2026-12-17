export function PlaceholderPage({ title, description }: { title: string; description: string }) {
  return <section className="page-card"><p className="eyebrow">Factory Monitoring System</p><h1>{title}</h1><p className="muted">{description}</p><div className="placeholder">This module is ready for the next implementation phase.</div></section>
}

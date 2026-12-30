import Link from "next/link";
import { ReactNode } from "react";
import { Icon } from "@/components/ui/icon";

export function AuthLayout({
  eyebrow,
  title,
  description,
  children,
}: {
  eyebrow: string;
  title: string;
  description: string;
  children: ReactNode;
}) {
  return (
    <main className="auth-screen">
      <section className="auth-story">
        <Link href="/login" className="brand-lockup"><span className="brand-mark"><Icon name="box" size={21} /></span><span className="brand-name">Northstar <span>distribution</span></span></Link>
        <div className="story-copy">
          <div className="story-kicker"><span className="status-dot" /> DISTRIBUTION OPERATIONS PLATFORM</div>
          <h1>Move business<br />forward with <em>clarity.</em></h1>
          <p>One secure workspace for the people, inventory, and decisions behind every delivery.</p>
          <div className="story-stats"><div><strong>One view</strong><span>for every operation</span></div><i /><div><strong>Built for teams</strong><span>designed to scale</span></div></div>
        </div>
        <div className="story-footer"><span>Northstar Distribution</span><span>Secure by design <Icon name="shield" size={14} /></span></div>
        <div className="story-orbit story-orbit-one" /><div className="story-orbit story-orbit-two" /><div className="story-glow" />
      </section>
      <section className="auth-panel">
        <div className="auth-panel-mobile-brand"><Link href="/login" className="brand-lockup"><span className="brand-mark"><Icon name="box" size={21} /></span><span className="brand-name">Northstar <span>distribution</span></span></Link></div>
        <div className="auth-content">
          <div className="auth-eyebrow">{eyebrow}</div>
          <h2>{title}</h2>
          <p className="auth-description">{description}</p>
          {children}
        </div>
        <div className="auth-panel-bottom">Northstar Distribution <span>·</span> Operations, in sync.</div>
      </section>
    </main>
  );
}

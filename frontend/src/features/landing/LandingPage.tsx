import { CallToActionSection } from './CallToActionSection'
import { DashboardPreviewSection } from './DashboardPreviewSection'
import { FeaturesSection } from './FeaturesSection'
import { HeroSection } from './HeroSection'
import { HowItWorksSection } from './HowItWorksSection'

/** Javna početna stranica (PLAN 6.3): opis, upute, screenshot dashboarda i poziv na registraciju. */
export function LandingPage() {
  return (
    <>
      <HeroSection />
      <FeaturesSection />
      <HowItWorksSection />
      <DashboardPreviewSection />
      <CallToActionSection />
    </>
  )
}

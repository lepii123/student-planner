import { CallToActionSection } from './CallToActionSection'
import { FeaturesSection } from './FeaturesSection'
import { HeroSection } from './HeroSection'
import { HowItWorksSection } from './HowItWorksSection'

/**
 * Javna početna stranica (PLAN 6.3). Screenshot dashboarda dodaje se kad dashboard postoji
 * (PLAN Faza 4, točka 5).
 */
export function LandingPage() {
  return (
    <>
      <HeroSection />
      <FeaturesSection />
      <HowItWorksSection />
      <CallToActionSection />
    </>
  )
}

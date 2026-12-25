# How portal users sign in: product comparison

Prepared on 25 December 2026 for decision OD-T9 in [open decisions](../decisions/open-decisions.md). Facts come from the vendors' own pages, linked at the end, unless marked otherwise. Nothing has been installed or tested. The legal points are an engineering reading, not legal advice.

> **Outcome:** the project owner chose ASP.NET Core Identity on 25 December 2026. See [ADR-016](../decisions/ADR/ADR-016.md). The text below is the advice as it was given.

## Recommendation

**Run Keycloak ourselves, in the same data centre as the platform.**

- It can run in Mozambique. None of the cloud services compared has a location there, and AlvorPay may be required to host its core systems in the country.
- It covers what the portals need: authenticator apps, passkeys, recovery codes, lockout, audit events and sign-in pages in European Portuguese.
- It runs on PostgreSQL 18, which we already use, and its licence costs nothing.

**The price is upkeep.** Keycloak would be one more server to run, back up and update. It published three patch releases between 5 November and 21 December 2026, some with security fixes. Someone must own that work.

Two answers would change the recommendation:

| If | Then |
|---|---|
| Nobody can commit to updating a Keycloak server promptly | Choose ASP.NET Core Identity. It adds no server, but we would build and maintain the account security ourselves |
| Counsel confirms in writing that AlvorPay may keep user accounts abroad | A cloud service becomes reasonable. Amazon Cognito in Cape Town is the nearest |

## Why location decides

Banco de Moçambique's Notice 6/GBM/2026 was published on 31 August 2026 and took effect 60 days later.

- It applies to credit institutions and *sociedades financeiras* (Article 2). Law 20/2020 counts payment service providers, including payment aggregators, as *sociedades financeiras* (Article 6).
- Core systems must be hosted in and operated from Mozambique (Article 7). Systems that are not core may be abroad, with the central bank's authorisation.
- The glossary names digital channels and the management of financial operations as core functions, and names security as a non-core one. Portal sign-in could be read either way.

So the notice would apply if AlvorPay is an aggregator, which is still open (OD-R1). A product that can run anywhere stays valid whatever the answer. A cloud service might have to be replaced, and moving accounts can force every user to set a new password.

## Comparison

"Not confirmed" means that we did not find it on the pages we read, not that it is missing.

| | Keycloak | ZITADEL | ASP.NET Core Identity | Entra External ID | Amazon Cognito | Auth0 |
|---|---|---|---|---|---|---|
| What it is | Server we run | Server we run, or cloud | Library in our API | Cloud | Cloud | Cloud |
| Can be in Mozambique | Yes | Yes, if we run it | Yes | No African location listed | No. Cape Town | No. South Africa only with a private deployment |
| Authenticator app | Yes | Yes | Yes | Yes, new in December 2026 | Yes | Yes, but the plan that includes it is not confirmed |
| Passkeys | Yes | Yes | Yes, but not as a second factor | Yes, with limits | Yes, from the Essentials plan | Yes |
| Sign-in pages in Portuguese | Portugal and Brazil, translated by the community | Not confirmed | We write them | Portugal and Brazil can be set; ready-made text not confirmed | Brazil only | Portugal and Brazil |
| PostgreSQL 18 | Yes | Yes | Not checked; uses our existing EF Core setup | Not needed | Not needed | Not needed |
| Licence | Apache 2.0 | AGPL 3.0 | Part of .NET | Commercial | Commercial | Commercial |
| Main weakness for us | Upkeep | Licence duties to check; update policy not found | We own more security code | Location | Location | Price |

## Cost

These assume up to 500 active portal users. That is our guess, not a forecast. SMS and email are extra.

| Product | Monthly price in US dollars |
|---|---|
| Keycloak | No licence fee. Server and staff time. Its guide gives about 1.25 GB of memory as the base for one instance |
| ZITADEL, run by us | No licence fee. Server and staff time |
| ZITADEL cloud | 0 for up to 100 daily users, then 100 |
| ASP.NET Core Identity | No licence fee. More development time |
| Entra External ID | 0 for the first 50,000 monthly users |
| Amazon Cognito, Essentials plan | 0 for the first 10,000 monthly users |
| Auth0, business plans | From 150, or 800 with the plan that includes every MFA feature |

Price hardly separates the products, except Auth0. Paid support for Keycloak exists as the Red Hat build of Keycloak; we have not asked for a quote.

## Why not the others

- **ZITADEL** is the closest alternative and needs less memory. Keycloak wins on a simpler licence, confirmed Portuguese pages and paid support from a large vendor.
- **ASP.NET Core Identity** would be the quickest start. We would then own sign-up, recovery, second-factor enrolment and account administration, where mistakes let attackers in. Microsoft also states that its passkeys have no built-in support as a second factor.
- **Entra External ID** lists no African storage location, and a tenant's location cannot be changed later. Mozambique is in its most expensive SMS group.
- **Amazon Cognito** is a good service with a nearby location. It fails only on hosting in Mozambique.
- **Auth0** costs the most and gives password data on request only, after a review with no promised date.

## How it would fit

This keeps [ADR-015](../decisions/ADR/ADR-015.md) unchanged.

1. The portal sends the user to Keycloak's sign-in page, in our colours.
2. The AlvorPay API completes the sign-in over OpenID Connect and sets the `HttpOnly` cookie. Tokens stay on the server.
3. Keycloak says who the user is. The Identity module decides which merchants they belong to and what they may do.

Step 3 matters most. Permissions stay in our database, under our tests and audit records, and changing the identity product later would not touch them.

**Recommended rules:** a second factor for everyone, by authenticator app or passkey, with recovery codes. No SMS codes: Keycloak does not appear to include them, and NIST's current guidance restricts them. Keep Keycloak's administration pages off the public internet.

## Before deciding for good

A short trial with invented users should prove that:

- a second factor can be required for every user
- the Portuguese pages are complete and pass our accessibility checks
- disabling a user ends their open portal sessions
- an update and a restore from backup both work

**Still needed from others**

- Counsel: do Notice 6/GBM/2026 and the cloud regulation (Decree 72/2025) apply to AlvorPay, and is portal sign-in a core system?
- A named person who will keep Keycloak updated
- An email service for password recovery

## Sources

- **Rules:** [Notice 6/GBM/2026](https://bancomoc.mz/media/j2fgaf3a/aviso-6_gbm_2026-de-18-de-agosto_-br_166_i_s%C3%A9rie_2026_31-de-agosto.pdf), [Law 20/2020](https://bancomoc.mz/media/sakomsy0/_pt_18_lei-20-2020_31-de-dezembro-lei-das-institui%C3%A7%C3%B5es-de-cr%C3%A9dito-e-sociedades-financeiras-licsf.pdf), [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html) (partly read)
- **Keycloak:** [releases](https://github.com/keycloak/keycloak/releases), [databases](https://www.keycloak.org/server/db), [administration guide](https://www.keycloak.org/docs/latest/server_admin/index.html), [sizing](https://www.keycloak.org/high-availability/single-cluster/concepts-memory-and-cpu-sizing), [licence](https://raw.githubusercontent.com/keycloak/keycloak/main/LICENSE.txt), [Portuguese texts](https://raw.githubusercontent.com/keycloak/keycloak/main/themes/src/main/resources-community/theme/base/login/messages/messages_pt.properties), [security policy](https://github.com/keycloak/keycloak/security/policy), [Red Hat build](https://access.redhat.com/products/red-hat-build-of-keycloak)
- **ZITADEL:** [prices](https://zitadel.com/pricing), [databases](https://zitadel.com/docs/self-hosting/manage/database), [production](https://zitadel.com/docs/self-hosting/manage/production), [second factors](https://zitadel.com/docs/guides/manage/console/default-settings), [licence](https://github.com/zitadel/zitadel)
- **ASP.NET Core Identity:** [passkeys](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/passkeys), [second factors](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/mfa)
- **Entra External ID:** [prices](https://www.microsoft.com/en-us/security/pricing/microsoft-entra-external-id/), [second factors and SMS groups](https://learn.microsoft.com/en-us/entra/external-id/customers/concept-multifactor-authentication-customers), [data location](https://learn.microsoft.com/en-us/entra/fundamentals/data-residency), [languages](https://learn.microsoft.com/en-us/entra/external-id/customers/how-to-customize-languages-customers)
- **Amazon Cognito:** [prices](https://aws.amazon.com/cognito/pricing/), [locations](https://docs.aws.amazon.com/general/latest/gr/cognito_identity.html), [plans](https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-sign-in-feature-plans.html), [languages](https://docs.aws.amazon.com/cognito/latest/developerguide/managed-login-localization.html)
- **Auth0:** [prices](https://auth0.com/pricing), [locations](https://auth0.com/docs/get-started/auth0-overview/create-tenants), [private deployment](https://auth0.com/docs/deploy-monitor/deploy-private-cloud/private-cloud-on-aws), [languages](https://auth0.com/docs/customize/internationalization-and-localization/universal-login-internationalization), [password export](https://auth0.com/docs/manage-users/user-migration/export-password-hashes-and-mfa-secrets)

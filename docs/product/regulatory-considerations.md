# Regulatory considerations

> This is an engineering reading of public documents, made on 25 December 2026. It is not legal advice. Qualified Mozambican counsel must confirm it before anyone relies on it.

## Main finding: AlvorPay may itself be a regulated business

Mozambican law recognises the *agregador de pagamento* (payment aggregator) as a category of payment service provider. Law 20/2020 defines it as a payment service provider whose main purpose is to facilitate consumer payments in electronic commerce. That is close to what AlvorPay does.

Working through licensed partners and not holding funds reduces risk, but we have found nothing that says it removes the need for authorisation. This is decision OD-R1 in [open decisions](../decisions/open-decisions.md).

## What the sources say

**Categories.** Payment service providers may be electronic money institutions, funds transfer institutions or payment aggregators. [Law 20/2020][law]

**Permitted operations.** Article 59 of the current regulation lets aggregators provide, among others, payment facilitation for third parties, payment initiation, and operational and ancillary services closely connected with payment services. [Decree 50/2024][decree]

**Company form.** An aggregator may be a *sociedade por quotas* or a *sociedade anónima* (Article 52). [Decree 50/2024][decree]

**Process.** Banco de Moçambique's published guide describes a decision period of 180 days, which can be interrupted if the application is incomplete. It also requires special registration and an inspection of the premises before operations start. [Licensing guide][guide]

**Capital.** The same guide lists minimum capital of 100,000 MT for aggregators limited to payment facilitation and 4,000,000 MT for those with the wider scope. [Licensing guide][guide]

**Hosting.** Notice 6/GBM/2026, in force since the end of October 2026, applies to credit institutions and *sociedades financeiras*. Law 20/2020 counts payment aggregators among the latter (Article 6). Their primary data centres and core systems must be in Mozambique (Articles 4 and 7). A secondary data centre or a system that is not core may be abroad, with authorisation. So if AlvorPay is an aggregator, this limits where the platform can run. [Notice 6/GBM/2026][hosting]

**Caution about the guide.** It is based on Decree 99/2019, which Decree 50/2024 revoked. Treat its capital amounts, time limits and document list as indicative until Banco de Moçambique or counsel confirms the current ones.

## Other areas to assess

| Area | Why it matters | Decision |
|---|---|---|
| Flow of funds | Determines whether AlvorPay ever controls customer or merchant money | OD-R2 |
| VukaSave | Pooled contributions may count as a different regulated activity | OD-R3 |
| Hosting | Notice 6/GBM/2026 and the cloud regulation, Decree 72/2025, may require hosting in Mozambique and a registered cloud provider. We have not read the decree | OD-R4, OD-T8 |
| Personal data | Phone numbers and transactions are personal data. Press reports say parliament approved a data protection bill in December 2026; we have not confirmed publication or its start date | OD-R4 |
| Cybersecurity | Laws 13/2026 and 14/2026 are [reported by PwC][pwc] to be in force since 29 September 2026. Banco de Moçambique's Notice 02/GBM/2024 sets cyber risk and resilience guidelines | OD-R4 |
| Merchant due diligence | Anti-money-laundering duties may apply to onboarding | OD-R5 |
| National payment network | [Notice 2/GBM/2026][network] sets rules for connecting to the *Rede Única Nacional* and replaces the 2015 notice. Its effect on card acquiring needs checking | OD-R6 |
| Card data | PCI DSS scope depends on the acquirer and checkout method. No compliance is claimed | OD-P3 |

## Working rules until this is settled

- Do not process real customer payments.
- Do not build balances, wallets, payouts or merchant settlement.
- Do not describe AlvorPay publicly as licensed, authorised or PCI DSS compliant.
- Keep the flow of funds and provider account ownership configurable, not assumed.

## Questions for counsel

1. Does AlvorPay's model make it a payment aggregator, or can it act as a technical supplier to a licensed partner?
2. Does the answer differ between Alvor's own applications and external merchants?
3. If authorisation is needed, what are the current capital, governance and reporting requirements?
4. If a partner's licence covers the activity, what must the contract and merchant terms say?
5. Which record-keeping, data location and incident-reporting duties apply? In particular, does Notice 6/GBM/2026 apply, and is portal sign-in a core system under it?
6. Can sandbox and pilot activity start before authorisation?

[law]: https://bancomoc.mz/media/sakomsy0/_pt_18_lei-20-2020_31-de-dezembro-lei-das-institui%C3%A7%C3%B5es-de-cr%C3%A9dito-e-sociedades-financeiras-licsf.pdf
[decree]: https://www.bancomoc.mz/media/jcdnvi0r/decreto-50-2024-11-de-julho-regulamento-da-lei-das-institui%C3%A7%C3%B5es-de-cr%C3%A9dito-e-sociedades-financeiras.pdf
[guide]: https://www.bancomoc.mz/media/g13mwypr/licenciamento-de-empresas-prestadoras-de-servi%C3%A7os-de-pagamentos.pdf
[hosting]: https://bancomoc.mz/media/j2fgaf3a/aviso-6_gbm_2026-de-18-de-agosto_-br_166_i_s%C3%A9rie_2026_31-de-agosto.pdf
[network]: https://www.bancomoc.mz/media/wztpx2vc/aviso-2-gbm-2026-de-2-de-junho-regras-de-liga%C3%A7%C3%A3o-%C3%A0-rede-%C3%BAnica-de-pagamentos.pdf
[pwc]: https://www.pwc.com/mz/pt/temas-actuais/leis-n-13-2026-n-14-2026-mocambique.html

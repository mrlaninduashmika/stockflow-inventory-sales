# Manual acceptance checklist

These are planned tests, not recorded passing results. Run on a fresh local database after a successful build.

| Test | Steps | Expected |
|---|---|---|
| Authentication | Open dashboard without sign-in | Redirect to login |
| Invalid password | Sign in with incorrect password | Generic error; repeated failed attempts lock account temporarily |
| Create product | Add SKU TEST-001, cost 100, price 150, opening stock 10, reorder 3 | Product appears, stock history +10 |
| Duplicate SKU | Create a second TEST-001 | Rejected |
| Update | Edit price or name | Catalog changes; stock unchanged |
| Receive stock | Adjust TEST-001 by +5, reason Delivery | Stock 15; audit entry +5 |
| Invalid removal | Adjust by -16 | Rejected; stock remains 15 |
| Checkout | Sell 2 TEST-001 units | Total 300, stock 13, one invoice, audit -2 |
| Oversell | Submit 14 units or bypass client quantity limit | Rejected server-side; stock unchanged |
| Duplicate item | Select same product twice | Rejected; no invoice |
| Multi-item atomicity | Submit one valid item and one unavailable/oversold item | No sale and no changes to either product |
| Concurrent checkout | Two browser sessions attempt to sell last available unit | Only one sale succeeds; stock never negative |
| Historical invoice | Edit TEST-001 price after sale | Previous invoice still shows 150 per unit |
| Low stock | Reduce TEST-001 to 3 | Dashboard and low-stock filter include it |
| Archive/restore | Archive TEST-001, open checkout, then restore | Archived item not available; restored item appears if in stock |
| Print | Open invoice and click Print / Save PDF | Browser print dialog; navigation excluded |
| Reporting | Filter to sale's Sri Lanka date | Revenue 300 and gross profit 100 for this sale; CSV matches |
| Staff authorization | Create staff account, sign in, manually visit /Products/Create and /Reports | Access denied; sales and inventory viewing work |
| Responsive | Resize to mobile width | Navigation toggle and horizontally scrollable tables work |
| Persistence | Restart application | Saved records remain, admin not duplicated |

Record date, environment, actual result and any bug you fix. Do not claim a test has passed until you execute it.

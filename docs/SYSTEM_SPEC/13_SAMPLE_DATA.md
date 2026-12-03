# Sample data

Synthetic scenario, 02/12/2026. Prices are per unit in Rs. Dates use DD/MM/YYYY. Example barcodes are fictional internal identifiers; batch dates are examples.

| Product | Barcode | Price | Batch | Expiry | Recorded units |
|---|---|---:|---|---|---:|
| Adult Dog Dry Food 1 kg | VET-001 | 1,500.00 | FD-A | 15/01/2027 | 12 |
| Kitten Wet Food 85 g | VET-002 | 450.00 | KF-A | 12/12/2026 | 8 |
| Oat Pet Shampoo 200 ml | VET-003 | 1,250.00 | SH-A | 10/06/2027 | 6 |
| Reflective Harness, 60 cm | VET-004 | 2,800.00 | — | — | 4 |
| Example Vet-Only Flea Tablet, 1 dose | VET-005 | 900.00 | FL-A | 22/12/2026 | 3 |
| Pet Dental Chews 7 pack | VET-006 | 650.00 | DC-A | 30/04/2027 | 5 |
| Example Canine Ear Care 30 ml | VET-007 | 1,100.00 | ER-A | 15/11/2026 | 9 |
| Clumping Cat Litter 5 kg | VET-008 | 2,400.00 | — | — | 20 |
| Soft Travel Carrier for Junior Cats and Toy-Breed Dogs, Washable Base and Dual Handle | VET-009 | 5,800.00 | — | — | 2 |
| Aquarium Water Conditioner 100 ml | VET-010 | 850.00 | AQ-A | 10/09/2027 | 10 |
| Stainless Pet Feeding Bowl | VET-011 | 1,450.00 | — | — | 15 |
| Dried Fish Dog Treats 200 g | VET-012 | 900.00 | TR-A | 16/02/2027 | 7 |
| Compostable Waste Bags 60 pack | VET-013 | 600.00 | — | — | 25 |
| Bird Seed Mix 500 g | VET-014 | 550.00 | BD-A | 01/03/2027 | 0 |
| Paw Balm 35 g | VET-015 | 1,350.00 | PB-A | 18/08/2027 | 11 |

For the batch-choice case, add another stock batch for VET-005, FL-B expiring 25/04/2027, with 5 units at Rs 950. Set reorder point 5 for VET-009 (two units, low stock), and 4 for VET-014 (zero, out of stock). VET-007 has nine recorded units, all expired for this scenario.

## Bills

| Bill | Sale contents | Discounts, amount due and status | Tender |
|---|---|---|---|
| 101 | VET-001 ×1 and VET-002 ×2 | Rs 2,400.00, paid | Cash Rs 2,500.00 tendered, Rs 100.00 change |
| 102 | VET-003 ×1 | 10% bill discount (Rs 125.00), Rs 1,125.00 paid | Debit/credit Rs 1,125.00, example reference DC-102 |
| 103 | VET-006 ×1 and VET-013 ×1 | Rs 1,250.00 paid | Cash Rs 500.00, bank transfer Rs 750.00 |
| 104 | VET-004 ×1 | Rs 2,800.00 originally paid, then voided for wrong item | Original cash Rs 2,800.00, no refund record |
| 105 | VET-005 ×1 from FL-B at Rs 950.00 | Rs 50.00 line discount, Rs 900.00 paid | Cash exactly Rs 900.00 |

**Customer example:** Demo Customer A, phone 000 000 0105, entered on bill 105 and saved as note text.

**Held bill:** “Courier pickup”, VET-009 ×1 and VET-011 ×2, Rs 8,700.00, no tender. Recall under Billing.

**Forty-line bill:** Use distinct active products DEMO-01 through DEMO-40, each with unit price Rs 100.00, stock five and no expiry. Add one of each in code order for 40 items at Rs 4,000.00. Tender Rs 5,000.00 cash for Rs 1,000.00 change. Distinct identifiers keep each item separate.

**Zero-data day:** Choose a day with no sales, payments, voids or deliveries in the selected period. Check zeros, empty bill results and no activity. Existing products and stock alerts can remain.

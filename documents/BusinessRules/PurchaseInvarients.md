# ✅ Invariantهای دامنه – کیف پول و جیب‌ها

این فایل شامل لیستی از قواعد تجاری (Invariants) است که در لایه دامنه باید **همیشه برقرار باشند**. این قواعد پایه‌ی تست‌های واحد و طراحی سیاست‌های اعتبارسنجی تراکنش در سیستم کیف پول هستند.

---

## 🧩 کیف پول و جیب‌ها

1. هر کیف پول تجاری فقط یک جیب دارد.  
   `wallet.Type == Commercial => wallet.Pockets.Count == 1`

2. کیف پول شخصی نمی‌تواند دو جیب با یک Policy داشته باشد.  
   `wallet.Type == Personal => distinct(wallet.Pockets.PolicyId).Count == wallet.Pockets.Count`

3. هر کیف پول باید دارای UserUniqueId و OwnerId باشد.  
   `wallet.UserUniqueId != null && wallet.OwnerId != null`

---

## 🔐 Policy و PolicyItem

4. هر Policy باید حداقل یک PolicyItem فعال داشته باشد.  
   `policy.PolicyItems.Any(item => item.IsActive == true) == true`

5. Policy فقط برای کیف پول شخصی یا تجاری تعریف می‌شود، نه هر دو.  
   `policy.IsForPersonalWallet != policy.IsForCommercialWallet`

6. Policy فقط شامل PolicyTypeهای از پیش تعریف‌شده باشد.  
   `policy.PolicyItems.All(item => item.Type ∈ StaticPolicyTypes)`

7. هر PolicyItem حداکثر یک سقف و یک کف مقدار دارد.  
   `policyItem.HasMaxAmount || policyItem.HasMinAmount`

---

## 💳 تراکنش خرید

8. در تراکنش خرید، جیب مبدا باید مجوز خرید داشته باشد.  
   `sourcePocket.Policy.Contains(PRCH_OUT) && PRCH_OUT.IsActive`

9. در تراکنش خرید، مبلغ باید بین سقف و کف مجاز باشد.  
   `PRCH_MIN <= amount <= PRCH_MAX`

10. در تراکنش خرید، جیب مقصد باید مجوز ورود پول با خرید داشته باشد.  
   `targetPocket.Policy.Contains(PRCH_IN) && PRCH_IN.IsActive`

---

## ⚙️ عمومی

11. هیچ دو PolicyItem نباید از یک نوع در یک Policy تکرار شده باشند.  
   `policy.PolicyItems.GroupBy(x => x.Type).All(g => g.Count() == 1)`

12. هر جیب باید دقیقاً یک Policy معتبر داشته باشد.  
   `pocket.PolicyId != null && IsValidPolicy(pocket.PolicyId) == true`

13. مقدار کف نباید بزرگ‌تر از سقف باشد.  
   `if (HasMin && HasMax) => MinAmount <= MaxAmount`

---

# منصة النور التعليمية — Al-Noor Educational Platform

منصة تعليمية متكاملة عربية 100% بتصميم حديث، مكوّنة من ثلاثة مشاريع:

| المشروع | المجلد | التقنية | المنفذ الافتراضي |
|---|---|---|---|
| الباك إند (API) | `backend/AlNoor.Api` | .NET Core 10 + MySQL + Swagger + SignalR | `http://localhost:5080` |
| تطبيق الموبايل | `mobile` | Vue 3 + Vite + Capacitor | `http://localhost:5173` |
| لوحة التحكم | `dashboard` | Vue 3 + Vite | `http://localhost:5174` |

---

## 1) تشغيل الباك إند (.NET Core 10)

المتطلبات: تثبيت **.NET 10 SDK** و **MySQL** يعمل محلياً.

1. عدّل بيانات الاتصال بقاعدة البيانات في `backend/AlNoor.Api/appsettings.json`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "server=localhost;port=3306;database=alnoor_db;user=root;password=كلمة_مرورك;TreatTinyAsBoolean=true"
   }
   ```

2. شغّل المشروع:

   ```bash
   cd backend/AlNoor.Api
   dotnet restore
   dotnet run
   ```

   عند أول تشغيل يتم إنشاء قاعدة البيانات والجداول تلقائياً وزرع بيانات تجريبية (أساتذة، مواد، باقات، محاضرات) وحساب إدارة افتراضي.

3. افتح Swagger على: `http://localhost:5080/swagger`

> **حساب الإدارة الافتراضي:** المستخدم `admin` — كلمة المرور `admin123` (يمكن تغييرها من `appsettings.json` ضمن `AdminSeed`).

> إذا فشل استرجاع حزمة `Pomelo.EntityFrameworkCore.MySql`، حدّث النسخة بأحدث إصدار: `dotnet add package Pomelo.EntityFrameworkCore.MySql`.

---

## 2) تشغيل تطبيق الموبايل (Vue + Capacitor)

```bash
cd mobile
npm install
npm run dev
```

افتح `http://localhost:5173`. التصميم بعرض جهاز موبايل ويتمركز تلقائياً على الشاشات الكبيرة.

- عنوان الـ API يُضبط في `mobile/src/config.js` (المتغيّر `API_BASE`).
- لتجربته على جهاز أندرويد حقيقي، استخدم IP جهاز الكمبيوتر بدل `localhost`.

### بناء تطبيق أندرويد عبر Capacitor

```bash
npm run build
npx cap add android
npm run cap:android   # يفتح المشروع في Android Studio
```

---

## 3) تشغيل لوحة التحكم (Vue)

```bash
cd dashboard
npm install
npm run dev
```

افتح `http://localhost:5174` وسجّل الدخول بحساب الإدارة (`admin` / `admin123`).

---

## تدفّق العمل (للطالب)

1. **واجهة البداية** → تسجيل / إنشاء حساب (الاسم الثلاثي، الهاتف، العمر، المرحلة، المدرسة).
2. **الرئيسية** → قسم الأساتذة + قسم الملازم + حالة الاشتراك.
3. **الاشتراكات** → باقات حسب المرحلة (للمرحلة كاملة فقط) → «اشترك الآن».
4. **الدفع** → اختيار طريقة الدفع + رفع صورة الوصل → بانتظار موافقة الإدارة.
5. **الإدارة** تراجع الوصل في لوحة التحكم → عند القبول يتولّد **كود تفعيل** ويُرسَل للطالب (واتساب + إشعار داخل التطبيق).
6. **المحاضرات** → الطالب يُدخل كود التفعيل → تُفتح الفيديوهات والملفات والملازم. كود غير صحيح ⇐ «الكود غير صالح أو الاشتراك غير مفعل».

## مزايا الزمن الحقيقي (SignalR)

- إشعارات التفعيل والمحتوى الجديد لحظياً.
- تحديث حالة الاشتراك فور موافقة الإدارة.
- دردشة مباشرة بين الطالب والإدارة.

نقطة الاتصال: `ws(s)://<host>/hubs/realtime?access_token=<JWT>`.

# CarsCompany System - Web API

هذا المشروع عبارة عن نظام لإدارة عمليات شركة سيارات، تم بناؤه باستخدام تقنيات حديثة ومعايير برمجية عالية لضمان القابلية للتوسع والصيانة.

##  الهندسة البرمجية 
المشروع مبني باتباع نمط **Clean Architecture** لضمان فصل المهام (Separation of Concerns)، حيث تم تقسيم الحل إلى 4 مشاريع أساسية:

1. **Company.Domain**: يحتوي على الكيانات الأساسية (Entities) وقواعد العمل.
2. **Company.Application**: يحتوي على الواجهات (Interfaces)، الـ DTOs، ومنطق الأعمال (Business Logic).
3. **Company.Infrastructure**: يحتوي على إعدادات قاعدة البيانات (Entity Framework) والتعامل مع البيانات الخارجية.
4. **Company.WebAPI**: نقطة الدخول للنظام وتوفر واجهة برمجية (Endpoints) للتفاعل مع النظام.

## التقنيات المستخدمة 
* **Framework:** .NET 10.0
* **Database:** SQL Server
* **ORM:** Entity Framework Core
* **Documentation:** Swagger (UI), Postman
* **Design Patterns:** Repository Pattern, Dependency Injection, SOLID Principles.

##  كيفية التشغيل (Setup)
1. قم بعمل Clone للمستودع.
2. تأكد من إعداد سلسلة الاتصال (Connection String) في ملف `appsettings.json`.
3.قم بعمل maigration لقاعدة البيانات باستخدام الأمر التالي في Package Manager Console:
   ```
   Add-Migration InitialCreate
   ```
   Update-Database
   ```
4. اضغط على F5 في Visual Studio؛ سيفتح النظام تلقائياً على واجهة Swagger.

---
**Prepared by:** Osama Moshtak

# GS1.ImageWatermark 🖼️

A specialized .NET library designed specifically for **GS1 Jordan**. This library provides a seamless way to automatically add the GS1 logo to any uploaded image. 

مكتبة .NET متخصصة مصممة خصيصاً لـ **GS1 Jordan**. توفر هذه المكتبة طريقة سهلة وسريعة لإضافة شعار GS1 تلقائياً إلى أي صورة يتم رفعها.

---

## Features | المميزات
- **Automatic GS1 Logo**: The logo is embedded within the library, no need to manage image paths.
- **Zero Configuration**: Just provide the input and output paths.
- **Optimized Placement**: Automatically places the logo in a professional position (Bottom Left) with smart scaling.
- **High Performance**: Built on top of `SixLabors.ImageSharp`.

- **شعار GS1 تلقائي**: الشعار مدمج داخل المكتبة، لا حاجة لإدارة مسارات الصور.
- **بدون إعدادات معقدة**: فقط قم بتحديد مسار الصورة الأصلية ومسار الحفظ.
- **تمركز ذكي**: يوضع الشعار تلقائياً في مكان احترافي (أسفل اليسار) مع تحجيم ذكي يتناسب مع حجم الصورة.
- **أداء عالي**: تعتمد على تقنيات معالجة صور متطورة.

---
## Compatibility | التوافق

This library supports:

- .NET 6
- .NET 7
- .NET 8
- .NET 9

تدعم هذه المكتبة الإصدارات التالية من .NET:

- .NET 6
- .NET 7
- .NET 8
- .NET 9
---
## Installation | التثبيت

Install via NuGet Package Manager:
```bash
dotnet add package Tareq.GS1Watermark
```

---

## How to Use | طريقة الاستخدام

The library is designed to be extremely simple. You only need to call one function:
تم تصميم المكتبة لتكون بسيطة للغاية. تحتاج فقط لاستدعاء وظيفة واحدة:

```csharp
using ImageWatermarkLib;

var processor = new WatermarkProcessor();

// That's it! The GS1 logo will be added automatically.
// فقط هكذا! سيتم إضافة شعار GS1 تلقائياً.
processor.AddImageWatermark("user_upload.jpg", "gs1_protected_image.jpg");
```

---

## Use Case | حالة الاستخدام
Ideal for web applications where users upload product images, and you want to ensure all images carry the **GS1** identity automatically upon upload.

مثالية لتطبيقات الويب حيث يقوم المستخدمون برفع صور المنتجات، وتريد التأكد من أن جميع الصور تحمل هوية **GS1** تلقائياً بمجرد الرفع.

---

## License | الترخيص
This project is licensed under the MIT License.

---
Developed for GS1 Jordan by **Tareq Alsadaqa**

🔗 LinkedIn:  
https://www.linkedin.com/in/tareq-alsadaqa-52098032a/
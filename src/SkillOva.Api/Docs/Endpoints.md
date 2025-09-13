# 📌 SkillOva API Endpoints Documentation

## 🔑 AccountController
| Endpoint         | Method | Auth         | Params                              | Response Example |
|------------------|--------|-------------|-------------------------------------|------------------|
| `/api/account/register` | POST   | ❌ Public    | email, password, fullName            | `"User registered"` |
| `/api/account/login`    | POST   | ❌ Public    | email, password                      | `"Login success"` |

---

## 🎫 CouponsController
| Endpoint        | Method | Auth (Roles)         | Params          | Response Example |
|-----------------|--------|----------------------|-----------------|------------------|
| `/api/coupons` | GET    | Admin, SuperAdmin    | —               | List of coupons |
| `/api/coupons` | POST   | Admin, SuperAdmin    | CouponDto       | Created coupon |
| `/api/coupons/{id}` | PUT | Admin, SuperAdmin   | id, CouponDto   | Updated coupon |
| `/api/coupons/{id}` | DELETE | Admin, SuperAdmin | id              | `204 NoContent` |

---

## 🎓 CoursesController
| Endpoint             | Method | Auth (Roles)       | Params                     | Response Example |
|----------------------|--------|--------------------|----------------------------|------------------|
| `/api/courses`       | GET    | Public             | —                          | List of courses with category, videos, files |
| `/api/courses/paged` | GET    | Public             | pageNumber, pageSize       | Paged list |
| `/api/courses`       | POST   | Admin, SuperAdmin  | title, description, price, instructorName, categoryId | Created course |
| `/api/courses/{id}`  | PUT    | Admin, SuperAdmin  | id, updated fields         | Updated course |
| `/api/courses/{id}`  | DELETE | SuperAdmin         | id                         | `204 NoContent` |

---

## 📂 CategoriesController
| Endpoint                     | Method | Auth (Roles)       | Params                | Response Example |
|------------------------------|--------|--------------------|-----------------------|------------------|
| `/api/categories/hierarchy`  | GET    | Public             | —                     | Nested categories |
| `/api/categories/children/{id}` | GET | Public             | parentId              | List of children |
| `/api/categories`            | GET    | Public             | —                     | All categories |
| `/api/categories`            | POST   | Admin, SuperAdmin  | name, description, parentId | Created category |
| `/api/categories/{id}`       | PUT    | Admin, SuperAdmin  | id, updated fields    | Updated category |
| `/api/categories/{id}`       | DELETE | SuperAdmin         | id                    | `204 NoContent` |

---

## 🎥 VideosController
| Endpoint             | Method | Auth (Roles)       | Params             | Response Example |
|----------------------|--------|--------------------|--------------------|------------------|
| `/api/videos/{courseId}` | GET | Admin, SuperAdmin  | courseId           | Course videos |
| `/api/videos`        | POST   | Admin, SuperAdmin  | VideoDto           | Created video |
| `/api/videos/{id}`   | PUT    | Admin, SuperAdmin  | id, VideoDto       | Updated video |
| `/api/videos/{id}`   | DELETE | Admin, SuperAdmin  | id                 | `204 NoContent` |
| `/api/videos/single/{id}` | GET | Admin, SuperAdmin | id                 | Single video |

---

## 🧑‍🎓 EnrollmentsController
| Endpoint             | Method | Auth (Roles)       | Params             | Response Example |
|----------------------|--------|--------------------|--------------------|------------------|
| `/api/enrollments/my-courses` | GET | Student, Admin, SuperAdmin | — | User’s enrolled courses |

---

## ⚙️ SettingsController
| Endpoint     | Method | Auth (Roles) | Params          | Response Example |
|--------------|--------|--------------|-----------------|------------------|
| `/api/settings` | GET | Public       | —               | Site settings |
| `/api/settings` | PUT | SuperAdmin   | SiteSettingDto  | Updated settings |

---

## 📊 AdminReportsController
| Endpoint             | Method | Auth (Roles)     | Params                | Response Example |
|----------------------|--------|------------------|-----------------------|------------------|
| `/api/adminreports/audit-logs` | GET | Admin, SuperAdmin | pageNumber, pageSize | Logs list |
| `/api/adminreports/dashboard-stats` | GET | Admin, SuperAdmin | — | Users count, revenue |
| `/api/adminreports/popular-courses` | GET | Admin, SuperAdmin | — | Top 5 courses |
| `/api/adminreports/discount-usage` | GET | Admin, SuperAdmin | — | Discount percentage |
| `/api/adminreports/enrollments` | GET | Admin, SuperAdmin | from, to | Enrollments report |
| `/api/adminreports/coupons` | GET | Admin, SuperAdmin | — | Coupons report |
| `/api/adminreports/finance` | GET | Admin, SuperAdmin | from, to | Financial report |

---

## 📂 DriveController
| Endpoint             | Method | Auth (Roles)     | Params                | Response Example |
|----------------------|--------|------------------|-----------------------|------------------|
| `/api/drive/upload`  | POST   | Admin, SuperAdmin | File                  | `{ fileId, viewLink }` |

---

📌 **ملاحظات:**
- كل الـ DTOs موجودة في `SkillOva.Api.DTOs`
- كل الكودات تسجل في **AuditLog** بشكل أوتوماتيكي.
- في الـ React، لازم دايمًا تبعت **JWT Access Token** في الـ `Authorization: Bearer <token>`.

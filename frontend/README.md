# WorkTrack Identity Frontend

Современный, красивый и удобный фронтенд для Identity Service WorkTrack.

## 🚀 Технологический стек

- **React 18+** с TypeScript
- **Vite 5** - быстрая сборка
- **React Router DOM 6** - маршрутизация
- **Zustand 4** - управление состоянием
- **TanStack Query v5** - кеширование и запросы
- **TanStack Table v8** - продвинутые таблицы
- **Tailwind CSS 3** - utility-first CSS
- **Radix UI** - доступные компоненты
- **React Hook Form + Zod** - формы и валидация
- **Sonner** - toast уведомления
- **Framer Motion** - анимации
- **Lucide React** - иконки
- **CMDK** - Command Palette

## 📦 Установка

```bash
npm install
```

## 🛠️ Разработка

```bash
# Запуск dev сервера
npm run dev

# Проверка типов
npm run type-check

# Линтинг
npm run lint

# Форматирование
npm run format
```

## 🏗️ Сборка

```bash
npm run build
npm run preview
```

## 📁 Структура проекта

```
src/
├── app/                    # Основной код приложения
│   ├── api/               # API клиенты
│   ├── components/         # Переиспользуемые компоненты
│   ├── features/           # Функциональные модули
│   ├── hooks/             # Кастомные хуки
│   ├── utils/             # Утилиты
│   ├── types/             # TypeScript типы
│   ├── stores/            # Zustand stores
│   └── config/            # Конфигурация
├── styles/                # Глобальные стили
└── public/                # Статические файлы
```

## 🎨 Дизайн-система

Используется современная дизайн-система WorkTrack с:
- Цветовой палитрой (Midnight Navy, Celestial Blue, Azure Mist, Coral Glow, Mint Frost)
- Glassmorphism эффектами
- Плавными анимациями
- Адаптивным дизайном

## ⌨️ Горячие клавиши

- `Ctrl/Cmd + K` - Command Palette
- `Ctrl/Cmd + /` - Справка по хоткеям
- `G + D` - Перейти на Dashboard
- `G + U` - Перейти к пользователям
- `G + R` - Перейти к ролям
- `G + S` - Перейти к симулятору
- `N` - Создать новый элемент
- `E` - Редактировать
- `Esc` - Закрыть модалку

## 🔐 Аутентификация

Поддержка:
- Email/Password
- SSO (Microsoft, Google, GitHub)
- 2FA
- Keycloak интеграция

## 📚 Документация

Полная документация доступна в `/docs` (будет добавлена).

## 🧪 Тестирование

```bash
npm run test
npm run test:ui
npm run test:coverage
```

## 📝 Лицензия

Proprietary - WorkTrack

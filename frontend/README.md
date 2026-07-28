# FisioTrack Web App 🩺💻

[![React](https://img.shields.io/badge/React-18.0-61dafb.svg)](https://react.dev/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-3.0-38b2ac.svg)](https://tailwindcss.com/)
[![Vite](https://img.shields.io/badge/Vite-5.0-646cff.svg)](https://vitejs.dev/)

A modern, responsive, and intuitive web application for physiotherapy clinic management. Designed for clinicians to manage patients, sessions, and schedules with ease.

## ✨ Key Features
- **Intuitive Dashboard:** Real-time overview of daily appointments and patient status.
- **Patient Clinical Records:** Easy-to-use forms for updating medical history and session notes.
- **Interactive Calendar:** Visual scheduling system for managing therapist availability.
- **Responsive Design:** Fully optimized for desktops, tablets, and mobile devices using Tailwind CSS.
- **Form Validation:** Robust client-side validation for secure data entry.

## 🚀 Technical Stack
- **Library:** React 18
- **Build Tool:** Vite
- **Styling:** Tailwind CSS
- **State Management:** React Context API / Hooks
- **Data Fetching:** Axios (integrated with FisioTrack API)
- **Icons:** Lucide React / Heroicons

## 📁 Project Structure
- `src/components`: Reusable UI components (Buttons, Modals, Inputs).
- `src/pages`: Main application views (Dashboard, Patients, Calendar).
- `src/services`: API client integration logic.
- `src/hooks`: Custom React hooks for business logic.
- `src/assets`: Images, styles, and branding assets.

## ⚙️ Development Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Keiner-2006/FisioTrack.git
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Set up Environment Variables:**
   Create a `.env` file referencing your backend API URL:
   ```env
   VITE_API_BASE_URL=http://localhost:5000/api
   ```

4. **Launch Dev Server:**
   ```bash
   npm run dev
   ```

## 🛤️ Roadmap
- [ ] Integration with Dark Mode.
- [ ] Implementation of PDF report generation for patients.
- [ ] Real-time notification system using SignalR.
- [ ] Multi-language support (i18n).

## 📄 License
This project is licensed under the MIT License.

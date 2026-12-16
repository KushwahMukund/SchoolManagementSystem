# School Management System - React Frontend

React (Vite + JavaScript) frontend using the exact same AdminLTE 3 template and connected to `SchoolManagementSystem2.API`.

## Prerequisites

- Node.js 18+
- Running `SchoolManagementSystem2.API` backend (default HTTPS URL: `https://localhost:7118`)

## Getting Started

```bash
cd SchoolManagementSystem.React
npm install
npm run dev
```

Vite dev server starts at `http://localhost:5173` and proxies `/api`, `/broadcastHub`, and `/chatHub` to `https://localhost:7118` (configurable via `VITE_API_TARGET`).

## Production Build

```bash
npm run build
```

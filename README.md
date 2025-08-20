# GroceryStoreInventoryManagement (MAUI)

A simple .NET MAUI app to manage a grocery store inventory, shop from that inventory, and tweak basic configuration (e.g., tax rate).  
This project targets **Mac Catalyst** on .NET 9 

---

## Features
- **Manage Inventory** – add, edit, delete items
- **Shop** – build a cart and see totals
- **Configuration** – set/save a tax rate using Preferences
- **Light/Dark theme** – colors/styles adapt to system theme

---

## Tech Stack
- **.NET**: 9.x
- **UI**: .NET **MAUI**
- **Target**: `net9.0-maccatalyst`
- **Toolkit**: CommunityToolkit.Maui (optional; used for some nicer layouts)
- **Storage**: in-memory + Preferences (no server/API or database)

---

## Prerequisites
- macOS with Xcode Command Line Tools
- .NET 9 SDK  
- MAUI workloads (at least Mac Catalyst):
  ```bash
  dotnet workload install maui-maccatalyst

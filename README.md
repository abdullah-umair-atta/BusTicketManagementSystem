
# 🚌 Bus Tickets Management System (BTMS)

<p align="center">

![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio)
![Architecture](https://img.shields.io/badge/Architecture-Layered-success?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Completed-blue?style=for-the-badge)

</p>

---

## 📖 About the Project

The **Bus Tickets Management System (BTMS)** is a console-based application developed in **C#** using **Object-Oriented Programming (OOP)** principles and **Layered Architecture**.

The system provides different interfaces for **Administrator**, **Manager**, and **Passenger**, allowing efficient bus management, ticket booking, seat cancellation, authentication, and persistent data storage through text files.

---

# ✨ Features

## 👨‍💼 Administrator

- Add new buses
- Update bus information
- Delete buses
- Activate/Deactivate buses
- View all buses

---

## 👨‍💻 Manager

- View available buses
- Search buses
- Check seat availability
- Monitor active buses

---

## 👤 Passenger

- Sign Up
- Login
- Search buses
- Book seats
- Cancel booking
- View booked tickets

---

# 🏗 Layered Architecture

```

```
            Presentation Layer (UI)
                     │
                     ▼
          Business Logic Layer (BL)
                     │
                     ▼
               Data Layer (DL)
```

```

### 📌 Layer Responsibilities

### Presentation Layer
- User Interface
- Menus
- User Input
- Validation

### Business Layer
- Business Logic
- Classes
- Objects
- Booking Operations

### Data Layer
- File Handling
- Data Storage
- Reading/Writing Files

---

# 📂 Project Structure

```

BTMS
│
├── PresentationLayer
│
├── BusinessLayer
│
├── DataLayer
│
├── Models
│
├── Resources
│
├── Program.cs
├── BTMS.sln
├── buses.txt
├── passengers.txt
├── README.md
└── BTMS_Documentation.pdf

````

---

# 🧩 OOP Concepts Used

✅ Classes & Objects

✅ Encapsulation

✅ Constructors

✅ Properties

✅ Layered Architecture

✅ Collections (List)

✅ File Handling

✅ Modular Programming

---

# 🛠 Technologies Used

| Technology | Purpose |
|------------|----------|
| C# | Programming Language |
| Visual Studio | IDE |
| .NET | Framework |
| Text Files | Data Storage |
| Layered Architecture | Software Design |

---

# 💾 Data Storage

The application stores all data inside text files.

- buses.txt
- passengers.txt

This ensures that all information remains available after restarting the application.

---

# 🚀 Getting Started

## Clone Repository

```bash
git clone https://github.com/abdullah-umair-atta/BusTicketManagementSystem
.git
````

---

## Run Project

1. Open **BTMS.sln**
2. Build Solution
3. Run the project

---

# 📸 Screenshots

## Main Menu

![Main Menu](BTMS/Screenshots/BTMS_Main.PNG)

---

## Admin Panel

![Admin Panel](BTMS/Screenshots/BTMS_Admin.PNG)

---

## Manager Panel

![Manager Panel](BTMS/Screenshots/BTMS_Manager.PNG)

---

## Passenger Panel

![Passenger Panel](BTMS/Screenshots/BTMS_Passenger.PNG)

---

# 📄 Documentation

Complete documentation is available here:

[📄 View Project Documentation](BTMS/BTMS_Documentation.docx)

---

# 📈 Future Improvements

* SQL Database Integration
* GUI using Windows Forms or WPF
* Online Ticket Booking
* QR Code Tickets
* Payment Gateway
* Email Notifications

---

# 👨‍💻 Developer

**Abdullah Umair**

Computer Science Student

[GitHub](https://github.com/abdullah-umair-atta)

[Portfolio](https://abdullah-umair-atta.github.io/MyPortfolio/)

[Linkedin](https://www.linkedin.com/in/abdullah-umair-atta/)


---

# ⭐ If you like this project

Give this repository a ⭐ on GitHub!

---

## 📜 License

This project is developed for **educational purposes** and learning Object-Oriented Programming concepts.

```
```

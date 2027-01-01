# Booking Doctor Appointment

## Table of Contents

- [Project Overview](#project-overview)
- [Project Structure](#project-structure)
- [Directory Description](#directory-description)
- [Key Files Description](#key-files-description)
- [How to Run](#how-to-run)
- [About the Author](#about-the-author)

---

## Project Overview

**Booking Doctor Appointment** is a desktop application developed using C# and Windows Forms (WinForms) that simplifies the process of booking doctor appointments. It allows users to enter patient information, select a medical specialty and doctor, and choose a suitable appointment date and time.

Once an appointment is submitted, the application uses the **Telegram Bot API** to send the booking details directly to a designated Telegram chat, providing a convenient way to receive appointment notifications.

## Project Structure

```text
DoctorAppointmentForm/
│
├── DoctorAppointmentForm/
│   ├── Data/
│   ├── Properties/
│   ├── packages/
│   ├── App.config
│   ├── AppIco.ico
│   ├── DoctorAppointmentForm.csproj
│   ├── Program.cs
│   ├── frmAppointment.cs
│   ├── frmAppointment.Designer.cs
│   └── frmAppointment.resx
│
├── .gitignore
├── DoctorAppointmentForm.sln
└── README.md
```

## Directory Description

| Directory / File | Description |
|---|---|
| `Data/` | Contains data-related files used by the application. |
| `Properties/` | Contains project properties, application resources, and settings. |
| `packages/` | Contains the NuGet packages used by the project. |
| `frmAppointment.cs` | Contains the main form code and appointment booking logic. |
| `DoctorAppointmentForm.sln` | The Visual Studio solution file used to organize and manage the project. |

## Key Files Description

| File | Description |
|---|---|
| `Program.cs` | Contains the application entry point and starts the main form. |
| `frmAppointment.cs` | Contains the appointment booking logic and event handling. |
| `frmAppointment.Designer.cs` | Contains the generated code for designing and initializing the form controls. |
| `frmAppointment.resx` | Stores resources associated with the appointment form. |
| `App.config` | Contains application configuration settings. |
| `AppIco.ico` | The application icon file. |
| `DoctorAppointmentForm.csproj` | Contains the project configuration and build settings. |
| `.gitignore` | Specifies files and directories that Git should ignore. |

## How to Run

1. Clone or download the repository.
2. Open `DoctorAppointmentForm.sln` using Visual Studio.
3. **Create a Telegram Bot:**
   - Open Telegram and search for `@BotFather`.
   - Send `/newbot` and follow the instructions to create your bot.
   - Copy the **Bot Token** provided by BotFather.
4. **Get your Chat ID:**
   - Open your bot and send it a message.
   - Open the following URL in your browser, replacing `{BOT_TOKEN}` with your actual Bot Token:

     ```text
     https://api.telegram.org/bot{BOT_TOKEN}/getUpdates
     ```

   - Find and copy your **Chat ID** from the response.
5. **Configure the Telegram Bot:**
   - Open the `SendTelegramMessage` function in the project.
   - Replace the default values of the `token` and `chat_id` variables with your own **Bot Token** and **Chat ID**, respectively.
6. Build the solution.
7. Run the application by pressing `F5` or clicking **Start** in Visual Studio.

## About the Author

**Developed By:** amr3a

This project was developed using C# and Windows Forms as part of my learning journey in software engineering and desktop application development.
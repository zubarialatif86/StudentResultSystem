Student Result System (Dockerized)
A simple and efficient Console-based application that captures student records (Name and Marks) and calculates the final result status (Pass/Fail). This project is built using .NET 8.0 and is fully containerized using Docker.

🚀 Features
Form 1 (Input Screen): An interactive console interface to enter the student's name and academic marks.

Form 2 (Result Screen): A formatted display showing the student's details and their Pass/Fail status.

Data Validation: Prevents application crashes by validating that marks are entered as numeric values.

Docker Integration: Portable and ready to run on any machine with Docker installed.

🛠️ Requirements
.NET 8.0 SDK

Docker Desktop (Running in Linux Containers mode)

💻 How to Run Locally (Without Docker)
Open your terminal or command prompt.

Navigate to the project directory.

Execute the following command:

Bash
dotnet run
🐳 How to Run with Docker
To run the application as a container, use these two commands in sequence:

1. Build the Docker Image
This command creates a "blueprint" of your application.

Bash
docker build -t student-app-8 .
2. Run the Container
The -it flag is required to allow interactive input in the console:

Bash
docker run -it student-app-8
📂 Project Structure
Program.cs: Contains the core logic for the input/output forms and result calculations.

Dockerfile: Configuration file used to build the .NET 8.0 container image.

README.md: Documentation and instructions for the project.

📝 Business Logic
Passing Criteria: A student is marked as PASS if they score 40 marks or higher.

Failing Criteria: Any score below 40 marks is marked as FAIL.

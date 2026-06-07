README

Project Information

Project Name: FashionUp – Game-Based Mobile App for Fashion & Textiles

Version: V1.2

Repository:
https://gitea.cidrmit.co/JonathanChristopherWenan/FashionUp.git



ABOUT THE PROJECT

FashionUp is an educational mobile application developed to help users learn about textiles, fibres, fabrics, and garment production through interactive gameplay. The application combines educational content with quizzes and challenges to create a more engaging learning experience.

The game contains multiple learning levels, background information pages, standard quizzes, and time trial quizzes. Users can learn about different textile concepts and test their understanding through a variety of question formats.

The application was developed as part of an academic software development project and aims to provide an engaging way for users to learn about fashion textiles, fibres, garment production processes, and textile selection factors.



RELEASE NOTES

This release includes:

• Home page navigation system
• Background information pages
• Educational content across multiple levels
• Standard Quiz mode
• Time Trial Quiz mode
• Level 3 number-based gameplay
• Progress tracking system
• Results and scoring system
• Medal and achievement tracking
• Settings functionality
• Android build support



SOFTWARE REQUIREMENTS

Before opening the project, ensure the following software is installed:

• Unity Hub
• Unity Editor 6000.4.0f1 (Unity 6.4)
• Unity Editor 6000.3.16f1 (Unity 6.3)
• Visual Studio 2019 or later
• GitHub Desktop or another Git client
• Xcode 16 or later (for macOS/iOS development)

Supported Operating Systems

• Windows 10 (Build 19043 or later)
• Windows 11
• macOS Ventura 13 or later
• Ubuntu 22.04 LTS
• Ubuntu 24.04 LTS

CPU Requirements

The processor must support one of the following architectures:

• x64 architecture with SSE2 instruction support
• Arm64 architecture

Graphics Requirements

Windows

• DirectX 10
• DirectX 11
• DirectX 12

macOS

• Metal

Linux

• OpenGL 3.2 or later
• Vulkan



RECOMMENDED HARDWARE

For the best development experience, the following hardware specifications are recommended.

Memory (RAM)

• Minimum recommended: 16 GB RAM
• Recommended for larger Unity projects and complex scenes: 64 GB RAM

Storage

• Minimum: 100 GB SSD
• Recommended: NVMe SSD for faster project loading, asset importing, and build generation

Graphics Card (GPU)

• Dedicated GPU with at least 1 GB VRAM
• Higher-end GPUs may improve editor performance and build times
• NVIDIA RTX 50-series or equivalent recommended for demanding Unity workloads

Development Tools

Windows

• Visual Studio Code 2019 or later
• C++ Development Tools required for IL2CPP builds

macOS

• Xcode 16 or later for iOS and tvOS deployment



INSTALLATION INSTRUCTIONS

1. Clone the Repository

Clone the project from the Gitea repository:

https://gitea.cidrmit.co/JonathanChristopherWenan/FashionUp.git

2. Install Unity

Open Unity Hub and install Unity Editor version 6000.4.0f1.

Install the following modules:

• Android Build Support
• Android SDK & NDK Tools
• OpenJDK
• Windows Build Support (IL2CPP)
• iOS Build Support
• Mac Build Support (if required)

3. Open the Project

4. Open Unity Hub.

5. Select Add Project from Disk.

6. Browse to the cloned FashionUp folder.

7. Open the project.

8. Allow Unity to import all assets and compile scripts.

Note: The first import may take several minutes.



RUNNING THE APPLICATION

To run the project:

1. Open the project in Unity.
2. Navigate to the Scenes folder.
3. Open the HomePage scene.
4. Click the Play button in Unity.

Verification Checklist

Before submission or testing, verify that:

• Home page loads correctly
• Background information pages open successfully
• Level information pages function correctly
• Standard Quiz mode works correctly
• Time Trial Quiz mode works correctly
• Settings page functions correctly
• No errors appear in the Unity Console



BUILDING THE ANDROID VERSION

To create an APK:

1. Open the project in Unity.
2. Select File → Build Profiles.
3. Add an Android Build Profile if one does not already exist.
4. Switch to the Android build profile.
5. Click Build.
6. Save the generated APK file.

The first build may take longer than normal as Unity generates the required build files.



DEPLOYMENT INFORMATION

FashionUp is currently not deployed to a public cloud platform.

The application is distributed through locally generated Android APK files for testing and demonstration purposes.

Cloud Deployment URL: Not Applicable



VERSION CONTROL

The project uses Gitea for version control and collaboration.

Repository URL:

https://gitea.cidrmit.co/JonathanChristopherWenan/FashionUp.git

Developers should regularly pull the latest changes before starting work and commit completed features using clear and meaningful commit messages.



CHANGE LOG

Version 1.0

Initial APK release containing:

• Home page
• Background information section
• About Us page
• Level information and mode pages
• Background music
• Scoreboard
• Levels 1–3 Standard Quiz functionality

Version 1.1

Feature update including:

• Levels 1–6 Standard Challenges
• Levels 1–6 Time Trial Challenges
• Updated About Us page information
• Reset Scores functionality
• New background images across the application
• Medal assets added to the scoreboard
• Updated congratulation messages

Version 1.2

UI and usability improvements:

• Consistent background image across application pages
• Updated MCQ button styling
• Improved button spacing on the Home page
• Updated About page styling to match Settings page
• Corrected results page text formatting
• Improved congratulation messages
• Brighter graduation hat medal design
• Fixed spelling, grammar, and punctuation issues in quiz questions
• Added additional spacing and padding around MCQ content
• General UI consistency improvements



PROJECT STRUCTURE

Assets

• Icons
• Material
• Prefabs
• QuestionsandAnswers
• Resources
• Scenes
• Scripts
• Settings
• Tests
• TextMesh Pro



NOTES

This project was developed as part of an academic software development project.

FashionUp is designed to provide an engaging learning experience that introduces users to textiles, fibres, garment production processes, and related fashion concepts through interactive educational content and quiz-based activities.

At the time of submission, the application is distributed through locally generated Android APK files and is not deployed to a public cloud environment.

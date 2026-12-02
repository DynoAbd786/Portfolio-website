using website.api.Models;

namespace website.api.Services
{
    public interface IProjectService
    {
        Task<List<Project>> GetProjectsAsync();
        Task<Project?> GetProjectByUrlAsync(string projectUrl);
    }

    public class ProjectService : IProjectService
    {
        public Task<List<Project>> GetProjectsAsync()
        {
            var projects = new List<Project>
            {
                new Project
                {
                    Title = "This Website (mkkai.dev)",
                    Description = "My portfolio, built in .NET 10 with Blazor. Pages are rendered on the server, the homepage has an interactive 3D workshop made with three.js, and there is an AI assistant plus an MCP server that AI agents can query. Tested with xUnit and Playwright and deployed on Render.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Portfolio",
                    ProjectUrl = "/projects/portfolio",
                    Tags = new[] { ".NET 10", "Blazor", "C#", "three.js", "Tailwind CSS", "MCP" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.SystemsInfrastructure, ProjectField.AiMl },
                    Result = "Built this site in .NET 10, with an AI assistant and an MCP server that AI agents can query.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Formula Student AI - Autonomous Racing Systems Development",
                    Description = "Autonomous racing system for the Formula Student AI competition. Developed SLAM and path-planning algorithms using ROS2, C++, and Python on Nvidia DGX hardware. A multidisciplinary engineering effort validating autonomous subsystems in simulated and real-world racing environments.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=FS-AI",
                    ProjectUrl = "/projects/formula-student-ai",
                    Tags = new[] { "Formula Student AI", "ROS2", "C++", "Python", "Autonomous Vehicles", "Simulation", "SLAM", "Ubuntu 24.04", "Docker", "Nvidia DGX Orin", "Team Project", "Localization", "Perception", "Path Planning", "Vehicle Control" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.AiMl, ProjectField.SystemsInfrastructure },
                    Result = "Joined a team building an autonomous race car, working with ROS2, SLAM and path planning.",
                    IsFeatured = false,
                    IsInDevelopment = false
                },
                new Project
                {
                    Title = "3D Reconstruction from a Single Video",
                    Description = "My master's group project: a pipeline that turns one video from an ordinary camera into a 3D mesh at real-world scale. It combines Depth Anything V3 and CoTracker3 with bundle adjustment and TSDF fusion, and needs no depth sensor or per-scene training. I led the team of five and built the integration stage.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=3D+Recon",
                    ProjectUrl = "/projects/3d-reconstruction",
                    GitHubUrl = "",
                    Tags = new[] { "Python", "PyTorch", "Open3D", "Computer Vision", "3D Reconstruction", "Bundle Adjustment", "Depth Estimation", "Point Tracking", "HPC", "Team Lead" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.VisionGraphics, ProjectField.AiMl },
                    Result = "Led a team of five building a 3D reconstruction pipeline from phone video, with 1.56 cm camera error on Replica.",
                    IsFeatured = true,
                    IsInDevelopment = false
                },
                new Project
                {
                    Title = "Advanced Software Engineering: Refactoring a Vehicle Simulator",
                    Description = "Coursework on VSim, a multithreaded Java simulator of autonomous vehicles. I wrote a JUnit test suite for its path logic, refactored its route finding with the Strategy pattern so it follows SOLID, and mapped the whole architecture in UML.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Software+Engineering",
                    ProjectUrl = "/projects/advanced-software-engineering",
                    Tags = new[] { "Java", "JUnit", "Maven", "Design Patterns", "SOLID", "UML", "Concurrency", "Refactoring" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.SystemsInfrastructure },
                    Result = "Refactored a multithreaded Java simulator with the Strategy pattern and backed it with 16 new unit tests.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Deep Learning: Image Classification and Captioning",
                    Description = "PyTorch coursework covering CNNs built and tuned from scratch, transfer learning with AlexNet, and image captioning with a ResNet50 encoder and a recurrent decoder, plus a comparison of CLIP-based captioning models.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Deep+Learning",
                    ProjectUrl = "/projects/deep-learning",
                    Tags = new[] { "Python", "PyTorch", "CNNs", "Transfer Learning", "RNNs", "Image Captioning", "CLIP", "Kaggle" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl, ProjectField.VisionGraphics },
                    Result = "Took a CNN from 45.8% to 77.3% accuracy on 30-class TinyImageNet, and built an image captioning model.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Coevolutionary Boids: Predators and Prey on the GPU",
                    Description = "A 3D flocking simulation where 1,000 prey and 50 predators evolve against each other through a genetic algorithm. GPU physics with CuPy, rendering with ModernGL, and a headless pipeline for 520-generation runs. A group project of three.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Boids",
                    ProjectUrl = "/projects/coevolutionary-boids",
                    Tags = new[] { "Python", "NumPy", "CuPy", "ModernGL", "Genetic Algorithms", "Swarm Intelligence", "Simulation", "Team Project" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl, ProjectField.ScientificBiomedical },
                    Result = "Evolved 1,000 flocking prey against 50 predators on the GPU, and found prey spread out rather than bunch up.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Evolving Foraging Agents with BEAST",
                    Description = "Individual coursework in BEAST, a C++ framework for evolving simulated creatures. I added new sensors, deeper neural networks and alternative fitness functions, and ran predator-prey co-evolution, with 5,000-generation experiments across five seeds.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=BEAST",
                    ProjectUrl = "/projects/evolutionary-agents",
                    Tags = new[] { "C++", "Genetic Algorithms", "Neural Networks", "Co-evolution", "Python", "Bash" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl, ProjectField.ScientificBiomedical },
                    Result = "Extended a C++ evolution framework with new sensors and deeper networks, tested over 5,000 generations.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Kubernetes at the Edge: Cloud vs Edge Benchmarking",
                    Description = "Deployed the same NGINX network function on Minikube and on a K3s edge node with one CPU, then load-tested both up to 500 concurrent users with ApacheBench while recording resource use.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Kubernetes",
                    ProjectUrl = "/projects/kubernetes-cloud-edge",
                    Tags = new[] { "Kubernetes", "K3s", "Minikube", "NGINX", "Python", "Bash", "ApacheBench", "Edge Computing" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.CloudDistributed },
                    Result = "Benchmarked Kubernetes on cloud and edge up to 500 users: the edge node served 18% fewer requests at peak.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Data Science: What Drives Public Support for Climate Action?",
                    Description = "Group coursework on the UNDP Peoples' Climate Vote 2024 survey: an analysis of age gaps in climate urgency, regression models predicting support for stronger commitments, and a clustering of 62 countries by their attitudes.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Data+Science",
                    ProjectUrl = "/projects/climate-data-science",
                    Tags = new[] { "Python", "pandas", "scikit-learn", "Random Forests", "k-means", "PCA", "Team Project" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl },
                    Result = "Modelled support for climate action across 62 countries and found trust in institutions, not worry, divides them.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Synergy: Code Intelligence Platform",
                    Description = "Builds a graph of a codebase in any of 8 languages and lets you query it from a web dashboard or an AI coding agent. It keeps snapshots over time, shows what changed between them, and gives agents 21 MCP tools to ask about the code directly. Python backend, React and TypeScript dashboard.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Synergy",
                    ProjectUrl = "/projects/synergy",
                    Tags = new[] { "Python", "React", "TypeScript", "SQLite", "tree-sitter", "MCP" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.ProductBusiness, ProjectField.AiMl },
                    Result = "Building a tool that turns a codebase in any of 8 languages into a graph that developers and AI agents can query.",
                    IsFeatured = true,
                    IsInDevelopment = true
                },
                new Project
                {
                    Title = "HireForge: AI-Run Coding Assessments",
                    Description = "A web app for hiring engineers. An AI agent builds a small codebase with planted bugs from the company's spec, candidates fix them in a sandboxed browser workspace with a terminal, tests and an AI assistant, and a separate reviewer scores the engineering and how well they used the AI. FastAPI and PostgreSQL, React and TypeScript, gVisor sandboxes.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=HireForge",
                    ProjectUrl = "/projects/hireforge",
                    Tags = new[] { "Python", "FastAPI", "PostgreSQL", "React", "TypeScript", "Docker", "gVisor", "LLMs" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.AiMl, ProjectField.ProductBusiness },
                    Result = "Building a hiring platform where AI writes the coding test, candidates take it in a sandbox, and a separate AI reviewer scores the work.",
                    IsFeatured = true,
                    IsInDevelopment = true
                },
                new Project
                {
                    Title = "Flow Diverter Deployment & Medical Simulation Platform",
                    Description = "A biomedical simulation tool, built in a summer internship, for predicting how flow-diverter stents deploy in patient-specific blood vessels. Built with Python, VMTK and GPU-accelerated visualisation. Vessel analysis, stent models and expansion forces work; the full deployment, with collision against the vessel wall, was left unfinished. I later rebuilt and finished it as a personal project, vsw.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Medical+Sim",
                    ProjectUrl = "/projects/medical-simulation",
                    Tags = new[] { "Python 3.10", "VMTK", "PyVista", "PyQt6", "Medical Imaging", "GPU Computing", "Biomedical Engineering", "Docker" },
                    Category = ProjectCategory.Professional,
                    Fields = new[] { ProjectField.ScientificBiomedical, ProjectField.VisionGraphics },
                    Result = "Built a GPU-accelerated tool for simulating flow-diverter stents in blood vessels, with stent models and joint-level expansion forces.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "vsw: Virtual Flow-Diverter Stent Deployment",
                    Description = "An open-source research tool that deploys a braided flow-diverter stent inside a 3D model of a patient's blood vessel. It finishes what my 2025 internship left open, fitting the stent to the vessel wall, and I rebuilt it from scratch in my own time. You place the stent, it opens on the GPU, and the result comes with checks and a fluid domain ready for a flow simulation. Python, NVIDIA Warp, VMTK and a Qt6 desktop app. Research use only, not for clinical use.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=vsw",
                    ProjectUrl = "/projects/vsw",
                    GitHubUrl = "https://github.com/DynoAbd786/vsw",
                    Tags = new[] { "Python", "NVIDIA Warp", "VMTK", "PyVista", "PySide6 (Qt6)", "GPU Computing", "Open Source" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.ScientificBiomedical, ProjectField.VisionGraphics },
                    Result = "Finished my internship's stent simulation in my own time: it deploys a braided stent in a patient's vessel in about 15 seconds.",
                    IsFeatured = true,
                    IsInDevelopment = true
                },
                new Project
                {
                    Title = "pNanoLocz: Python AFM Analysis Platform Development",
                    Description = "A Python rebuild of a MATLAB analysis tool for Atomic Force Microscopy (AFM), with a modular PyQt6 interface and support for several microscope file formats.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=pNanoLocz",
                    ProjectUrl = "/projects/pnanolocz",
                    Tags = new[] { "Python", "PyQt6", "NumPy", "MATLAB", "AFM Analysis", "Scientific Computing", "GUI Development", "File Parsing" },
                    Category = ProjectCategory.Professional,
                    Fields = new[] { ProjectField.ScientificBiomedical },
                    Result = "Led the rebuild of a MATLAB microscopy tool in Python, making it about 50% faster, and mentored an intern.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Medical AI Research: Patient-Centric EHR System",
                    Description = "Patient-centric AI system designed to reduce NHS administrative burden via automated documentation. Integrates GPT-4 and speech-to-text to streamline electronic health records while ensuring GDPR compliance. Validated through pilot studies to enhance clinical workflow efficiency.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=NHS+AI+System",
                    ProjectUrl = "/projects/data-mining",
                    Tags = new[] { "Data Mining", "Text Analytics", "GPT-4 API", "Healthcare AI", "NHS Integration", "SpaCy NER", "CRISP-DM", "GDPR Compliance", "Speech-to-Text", "Medical Documentation" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl, ProjectField.ScientificBiomedical },
                    Result = "Designed a framework for using GPT-4 to mine NHS clinical data, with a GDPR plan and a cost-benefit model.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Numerical Methods for Predator-Prey Systems",
                    Description = "A Python solver for a predator-prey system of differential equations, with Euler and Runge-Kutta methods written by hand and their errors compared.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Numerical+Methods",
                    ProjectUrl = "/projects/numerical-computation",
                    Tags = new[] { "Python", "NumPy", "Matplotlib", "Numerical Analysis", "Differential Equations", "Scientific Computing", "Performance Analysis", "Mathematical Modeling" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.ScientificBiomedical },
                    Result = "Implemented Euler and Runge-Kutta solvers in Python and analysed their error and stability on predator-prey models.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "AI-Powered Mental Health App Design",
                    Description = "A technical design for a mental health platform for university students worldwide: an AI-assisted (ChatGPT-4) architecture with strict privacy controls, and a roadmap covering compliance, API integration and scaling.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Mental+Health+App",
                    ProjectUrl = "/projects/mental-health-app",
                    Tags = new[] { "Software Engineering", "AI Integration", "ChatGPT-4", "System Design", "UML", "Agile Development", "Ethics & Privacy", "Healthcare Technology" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.ProductBusiness, ProjectField.AiMl },
                    Result = "Designed an AI-assisted mental health app for university students, including how their data is kept private.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "TerraTracker - GPS Route Tracking Platform",
                    Description = "A GPS route-sharing app built by a team of six with Flask, PostgreSQL and Leaflet.js, with CI/CD pipelines and Docker.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=TerraTracker",
                    ProjectUrl = "/projects/terratracker",
                    Tags = new[] { "Team Project", "Flask", "Python", "PostgreSQL", "Agile", "Git Workflow", "Docker", "CI/CD", "Leaflet.js", "RESTful API" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.CloudDistributed },
                    Result = "Shipped a GPS route-tracking web app in a 6-person agile team, with Flask, PostgreSQL, CI/CD and Docker.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Project Synapse - AI Healthcare Documentation",
                    Description = "Strategic business plan for an AI healthcare documentation system, addressing the £2bn NHS digitalization market. Analyzes financial viability and competitive strategy (Blue Ocean) for a speech-to-text solution. Targets reduced clinician burnout through automated patient record generation.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Project+Synapse",
                    ProjectUrl = "/projects/business-plan",
                    Tags = new[] { "Business Planning", "Healthcare Technology", "AI Documentation", "NHS Integration", "Market Research", "Blue Ocean Strategy", "Entrepreneurship", "Speech-to-Text" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.ProductBusiness, ProjectField.AiMl },
                    Result = "Wrote a business plan for an AI tool that turns NHS consultations into notes, with market research and financials.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Advanced CFD Blood Flow Simulation (XLB)",
                    Description = "High-performance CFD framework simulating blood flow in aneurysms using GPU acceleration (CUDA). Extended the XLB library to achieve 2,340+ MLUPS with physiological accuracy. Enables rapid clinical risk assessment significantly faster than traditional methods.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=XLB+CFD+Simulation",
                    ProjectUrl = "/vascular-blood-flow",
                    Tags = new[] { "Python", "XLB Framework", "CUDA", "CFD", "Lattice Boltzmann Method", "GPU Computing", "Medical Simulation", "Blood Flow", "Aneurysm Risk Assessment", "ParaView", "Docker" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.ScientificBiomedical },
                    Result = "Extended the XLB GPU fluid solver to simulate blood flow in aneurysms at over 2,340 MLUPS.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Machine Learning: Regression & Dimensionality Reduction",
                    Description = "Dimensionality reduction (PCA/ICA) and regression written from scratch and applied to high-dimensional datasets.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Machine+Learning",
                    ProjectUrl = "/projects/machine-learning",
                    Tags = new[] { "Python", "Machine Learning", "Regression Analysis", "PCA", "ICA", "Statistical Modeling", "Data Science", "NumPy", "Scikit-learn", "Dimensionality Reduction" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl },
                    Result = "Implemented regression with custom basis functions and PCA from scratch, applied to 3D medical data.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Azure Serverless Inventory Management System",
                    Description = "Cloud-native inventory management system built on Azure serverless architecture. Orchestrates Azure Functions, Cosmos DB, and Event Grid for a scalable, event-driven workflow. Exemplifies modern microservices design and automated DevOps deployment standards.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Distributed+Systems",
                    ProjectUrl = "/projects/distributed-systems",
                    Tags = new[] { "Azure", "Serverless", "Distributed Systems", "Cloud Computing", "Microservices", "Event-Driven Architecture", "DevOps", "API Management", "Cosmos DB", "Azure Functions" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.CloudDistributed },
                    Result = "Built an event-driven serverless inventory system on Azure Functions and Cosmos DB, benchmarked for cold starts and throughput.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "AI Search Algorithms: Sliding Block Puzzle Analysis",
                    Description = "A comparison of search algorithms (A*, BFS, DFS) on puzzle states, with tuned heuristics and a look at how much of the search space each one explores.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=AI+Search",
                    ProjectUrl = "/projects/ai-search-algorithms",
                    Tags = new[] { "Python", "Artificial Intelligence", "Search Algorithms", "A* Algorithm", "Heuristics", "Problem Solving", "State Space Search", "Algorithm Analysis", "BFS", "DFS" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl },
                    Result = "Compared A*, BFS and DFS on sliding-block puzzles and designed heuristics to shrink the search space.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Machine Learning: Decision Trees for Fraud Detection",
                    Description = "An ID3 decision tree written from scratch for detecting financial fraud, built on information gain and entropy.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Decision+Trees",
                    ProjectUrl = "/projects/ai-decision-trees",
                    Tags = new[] { "Python", "Machine Learning", "Decision Trees", "Fraud Detection", "Classification", "ID3 Algorithm", "Data Mining", "Financial Security", "Supervised Learning", "Feature Selection" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl },
                    Result = "Implemented ID3 decision trees from scratch to classify fraudulent financial transactions.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Advanced Parallel Computing: OpenMP, MPI & OpenCL",
                    Description = "High-performance computing project spanning MPI, OpenMP, and OpenCL paradigms. Achieved nearly linear (3.09x) speedup on distributed systems and accelerated heat equation solvers on GPUs. Proves mastery of parallel architecture, memory optimization, and thread synchronization.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Parallel+Computing",
                    ProjectUrl = "/projects/parallel-computing",
                    Tags = new[] { "OpenMP", "MPI", "OpenCL", "C Programming", "Parallel Computing", "GPU Programming", "Distributed Systems", "Performance Analysis", "High Performance Computing", "CUDA" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.SystemsInfrastructure, ProjectField.CloudDistributed },
                    Result = "Parallelised solvers with MPI, OpenMP and OpenCL, reaching a near-linear 3.09x speedup on distributed runs.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Autonomous Robot Navigation & Object Detection",
                    Description = "A ROS2 navigation system for a simulated robot, combining SLAM, YOLOv8 object detection and motion planning to map a space and move around it.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Autonomous+Robotics",
                    ProjectUrl = "/projects/autonomous-robotics",
                    Tags = new[] { "ROS2", "Python", "Computer Vision", "SLAM", "YOLOv8", "OpenCV", "TurtleBot3", "Gazebo", "Motion Planning", "Autonomous Systems" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.AiMl, ProjectField.VisionGraphics },
                    Result = "Built a ROS2 robot that maps its surroundings with SLAM and finds objects with YOLOv8.",
                    IsFeatured = true
                },
                new Project
                {
                    Title = "3D OpenGL Renderer with Advanced Graphics Pipeline",
                    Description = "A real-time 3D renderer in C++ and modern OpenGL, with custom shaders, terrain generation and lighting.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=OpenGL+Renderer",
                    ProjectUrl = "/projects/opengl-renderer",
                    Tags = new[] { "OpenGL", "C++", "Computer Graphics", "3D Rendering", "Shader Programming", "Terrain Visualization", "Real-time Rendering", "Collaborative Project" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.VisionGraphics },
                    Result = "Built a real-time C++ OpenGL renderer with custom shaders, terrain generation and lighting.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "xv6 Operating System Development & Custom Shell",
                    Description = "Kernel-level development extending the xv6 educational operating system. Implemented a custom Unix-style shell, system calls, and process management features. Provides a deep dive into low-level memory management and OS architecture.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=xv6+OS",
                    ProjectUrl = "/projects/xv6-operating-system",
                    Tags = new[] { "C Programming", "Operating Systems", "Unix Shell", "Kernel Development", "System Calls", "Process Management", "Memory Management", "xv6" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.SystemsInfrastructure },
                    Result = "Extended the xv6 kernel with new system calls and process management, and wrote a Unix-style shell.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Quantum Dot Investment Case",
                    Description = "Technical business case analyzing the commercial viability of quantum dot manufacturing. Explores applications in photonic quantum computing and future displays. Bridges deep tech research with market impact assessment for emerging nanotechnologies.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Quantum+Dots",
                    ProjectUrl = "/projects/quantum-dots",
                    Tags = new[] { "Nanotechnology", "Quantum Computing", "Business Analysis", "Investment Strategy", "Market Research", "Photonic Computing", "Quantum Dots", "Technology Assessment" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.ProductBusiness },
                    Result = "Wrote an investment case for a quantum dot spin-out, aimed at photonic quantum computing.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Custom Image Format & Compression System",
                    Description = "Image processing in plain C, with custom binary file formats and compression, written to keep memory use and processing time down.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=C+Programming",
                    ProjectUrl = "/projects/c-programming",
                    Tags = new[] { "C Programming", "Image Processing", "Compression Algorithms", "File Formats", "Memory Management", "Systems Programming", "Bit Manipulation", "Algorithm Optimization" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.SystemsInfrastructure, ProjectField.VisionGraphics },
                    Result = "Wrote a custom binary image format and compression system in plain C.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "2D Graphics Fundamentals & Rasterization Engine",
                    Description = "Fundamental 2D rasterization engine built from scratch in C++. Implements line drawing and rendering algorithms to visualize geometric primitives. Validates core mathematical concepts behind modern computer graphics systems.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=2D+Graphics",
                    ProjectUrl = "/projects/graphics-fundamentals",
                    Tags = new[] { "C++", "Computer Graphics", "2D Rendering", "Rasterization", "Algorithm Implementation", "Performance Analysis", "Graphics Primitives", "Mathematical Modeling" },
                    Category = ProjectCategory.Academic,
                    Fields = new[] { ProjectField.VisionGraphics },
                    Result = "Built a 2D rasterisation engine from scratch in C++, drawing lines and primitives pixel by pixel.",
                    IsFeatured = false
                },
                new Project
                {
                    Title = "Home Lab & Remote Infrastructure",
                    Description = "A desktop with an RTX 5090 running local LLMs (llama.cpp and Hermes) and coding agents, and an always-on Raspberry Pi, linked to my laptop and phone over Tailscale. Friends can use the GPU for research through a shared, access-controlled workspace.",
                    ImageUrl = "https://placehold.co/600x400/1a1a1a/ffffff?text=Home+Lab",
                    ProjectUrl = "/projects/home-lab",
                    Tags = new[] { "Tailscale", "Linux", "llama.cpp", "Docker", "Raspberry Pi", "Self-Hosting" },
                    Category = ProjectCategory.Personal,
                    Fields = new[] { ProjectField.SystemsInfrastructure, ProjectField.AiMl },
                    Result = "Set up local LLMs and coding agents on a home GPU server, reachable anywhere over an encrypted Tailscale mesh.",
                    IsFeatured = true
                }
            };

            return Task.FromResult(projects);
        }

        public async Task<Project?> GetProjectByUrlAsync(string projectUrl)
        {
            var projects = await GetProjectsAsync();
            return projects.FirstOrDefault(p => p.ProjectUrl.Equals(projectUrl, StringComparison.OrdinalIgnoreCase));
        }
    }
}
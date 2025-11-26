# Design Patterns - Observer

This repository showcases an implementation of the Observer design pattern in C#. The code demonstrates how a subject can notify multiple observers of state changes automatically, decoupling the subject from its dependents. This pattern is useful for building systems with dynamic dependencies, such as event-driven architectures or publish/subscribe systems.

## Table of Contents
1. [Introduction](#introduction)
2. [Implementation Overview](#implementation-overview)
3. [Installation](#installation)
4. [Usage](#usage)
5. [Contributing](#contributing)
6. [License](#license)
7. [Contact](#contact)

## Introduction
The Observer design pattern is a behavioral pattern that establishes a one-to-many dependency between objects. When the state of the subject changes, all its observers are automatically notified and updated. This allows for a clean separation of concerns and promotes loose coupling between components.

## Implementation Overview
This repository provides a C# implementation of the Observer design pattern. Key components of the code include:

- **IObserver Interface**: Defines the method that observers must implement to receive updates.
- **ISubject Interface**: Defines methods for attaching, detaching, and notifying observers.
- **NewsAgency Class**: A concrete implementation of the subject that manages observers and propagates updates.
- **NewsSubscriber Class**: A concrete implementation of an observer that reacts to updates from the subject.
- **Program Class**: Demonstrates how to use the pattern by creating subjects, attaching observers, and triggering updates.

## Installation
To get started with this project, clone the repository to your local machine:

```bash
git clone https://github.com/MansourJouya/DesignPattern-Observer.git
```

Navigate into the project directory:

```bash
cd DesignPattern-Observer
```

Open the solution in Visual Studio or your preferred C# development environment to explore the implementation.

## Usage
1. Open the solution file (.sln) in your C# development environment.
2. Run the `Program` class to see the Observer pattern in action.
3. Customize the `NewsAgency` and `NewsSubscriber` classes to simulate different scenarios or extend the functionality.

### Example Output:

```
Publishing first news update...
Subscriber Alice received update: Breaking News: Observer pattern implemented in C#!
Subscriber Bob received update: Breaking News: Observer pattern implemented in C#!
Subscriber Charlie received update: Breaking News: Observer pattern implemented in C#!

Publishing second news update...
Subscriber Alice received update: Update: Second news delivered successfully!
Subscriber Charlie received update: Update: Second news delivered successfully!
```

## Contributing
Contributions are welcome! If you would like to contribute to this project, please follow these steps:

1. Fork the repository.
2. Create a new branch (e.g., `git checkout -b feature/YourFeature`).
3. Make your changes and commit them (e.g., `git commit -m "Add some feature"`).
4. Push to the branch (e.g., `git push origin feature/YourFeature`).
5. Open a pull request.

## License
This project is licensed under the MIT License. See the [LICENSE](LICENSE.txt) file for details.

## Contact
For any inquiries, feel free to reach out at jouya.m@gmail.com.

# Reinforcement Learning to Train an Agent to Maximize the Score in the Chrome Dino Game

## Overview

This Unity project implements a variant of the **Chrome Dino Game**, enhanced with a **Reinforcement Learning (RL)** agent capable of autonomously playing and maximizing its score.  
The agent is trained using **Unity ML-Agents**.

The main goal is to train a neural network to learn optimal behaviors, jumping over obstacles and collecting coins, to achieve the highest possible score in an endless runner scenario.

## Demo

![Demo](Demo.gif)

## Setup

### 1. Preliminary Operations

1. Install **Python 3.9** from:  
   [https://www.python.org/ftp/python/3.9.9/python-3.9.9-amd64.exe](https://www.python.org/ftp/python/3.9.9/python-3.9.9-amd64.exe)

   > ⚠️ Newer versions of Python do not need to be uninstalled.

2. Verify installation with:
   ```bash
   py --list
    ```

If `python 3.9` appears in the list, the installation was successful.


### 2. Create a Virtual Environment

Open a PowerShell terminal **as Administrator**, navigate to your desired directory, and run:

```bash
py -3.9 -m venv <venv_name>
```


### 3. Activate the Virtual Environment - Windows

```bash
$policy = Get-ExecutionPolicy  
Set-ExecutionPolicy Unrestricted  
./venv/Scripts/Activate.ps1   
Set-ExecutionPolicy $policy
```


### 4. Install ML-Agents

Inside the virtual environment:

```bash
pip install mlagents
```

If successful, running:

```bash
mlagents-learn
```

should display the Unity logo.


### 5. Common Errors and Fixes

| Error| Solution|
|- | -|
| `TypeError: Descriptors cannot not be created directly...`             | `pip install protobuf==3.20.*` |
| `AssertionError: A compatible version of PyTorch was not installed...` | `pip install torch`            |
| `ModuleNotFoundError: No module named 'packaging'`                     | `pip install packaging`        |


## Training the Agent

Start training using default configuration:

```bash
mlagents-learn .\config\ppo\Brain.yaml --run-id=firstattempt
```

* `firstattempt`: identifier for the current training session.
  Use a **new run-id** to start a clean training session.


## Imitation Learning Setup

Imitation Learning allows the agent to learn from player demonstrations before using Reinforcement Learning.

### Create a Demonstration

1. Enable the **Record** option to the agent.
3. Set:

   * A **demo name** (e.g., `partita2000.demo`)
   * The **save path** for demonstrations.
   * `Num Steps to Record = 0` (record the entire session)
4. In **Behavior Parameters**, select `Heuristic Only`.
5. Play manually and perform a good gameplay session.

After recording, edit your `.yaml` configuration as follows:

```yaml
behaviors:
  PlayerAgent:
    trainer_type: ppo
    hyperparameters:
      batch_size: 128
      buffer_size: 2048
      learning_rate: 0.0009
      beta: 0.01
      epsilon: 0.2
      lambd: 0.95
      num_epoch: 3
      learning_rate_schedule: linear
    network_settings:
      normalize: false
      hidden_units: 256
      num_layers: 2
      vis_encode_type: simple
    reward_signals:
      extrinsic:
        gamma: 0.99
        strength: 1.0
      gail:
        strength: 0.9
        demo_path: .\Game\demos\partita2000.demo
    behavioral_cloning:
      strength: 0.9
      demo_path: .\Game\demos\partita2000.demo
    keep_checkpoints: 5
    max_steps: 1000000
    time_horizon: 128
    summary_freq: 5000
    threaded: false
```

* `demo_path`: path to your recorded `.demo` file.
* Adjust `strength` values to balance imitation vs. exploration.

### Important Notes

* During **training**, disable `Heuristic Only` and uncheck `Record`.
* Set `time-scale = 1` for stable gameplay physics.

## Game and Learning Environment

The Unity environment reproduces the **Chrome Dino Game** with added **bonus coins**.
An object called `Spawner` randomly instantiates **obstacles** (cacti, birds) or **coins** every 1–1.5 seconds.

Agent actions:

* **Walk** (default state)
* **Jump** (to avoid obstacles or collect coins)

The agent’s **observations** include:

* Player’s Y position
* Player velocity
* Ray perception sensor data


## Reinforcement Learning Process

1. The agent receives the environment’s current state ( S_0 ).
2. Based on ( S_0 ), it performs an action ( A_0 ) (e.g., jump).
3. The environment transitions to a new state ( S_1 ).
4. The agent receives a reward ( R_1 ) (e.g., +1 for coin, −1 for hitting an obstacle).

The goal is to maximize the cumulative reward over time.


## Neural Network Configuration

ML-Agents uses a **Feed Forward Neural Network** for the agent’s policy.
The network typically includes:

* 2 hidden layers
* 256 hidden units per layer
* PPO as the optimization algorithm

Key PPO equation:
[
\nabla J(\theta) = E_{\pi_\theta}[\nabla_\theta \log \pi_\theta(a_t|s_t)\hat{A_t}]
]
where ( \hat{A_t} ) is the advantage function estimating the quality of an action.


## Hyperparameters

Key parameters in the YAML configuration:

| Parameter              | Description                                                  |
|- | -|
| **beta**               | Entropy regularization strength                              |
| **epsilon**            | Controls policy update step size                             |
| **lambda**             | Balances bias and variance in advantage estimation           |
| **num_epoch**          | Number of optimization passes per batch                      |
| **reward_signals**     | Define extrinsic and imitation learning signals              |
| **behavioral_cloning** | Enables imitation from demonstrations                        |
| **gail**               | Uses a discriminator to distinguish expert vs. agent actions |
| **hidden_units**       | Size of each hidden layer                                    |
| **num_layers**         | Number of hidden layers                                      |
| **learning_rate**      | Learning rate for PPO updates                                |


## Experiment Summary

Several experiments were conducted varying:

* The number of agent lives
* Reward structures
* Use of Imitation Learning
* Observation configurations

| Test                    | Imitation Learning | Lives | Max Score | Max Coins | Notes                               |
|-- |- |-- | -|- |-- |
| RL only                 | No                 | 1     | 75        | 0         | Short episodes, poor learning       |
| RL only                 | No                 | 5     | 235       | 7         | Longer episodes, better learning    |
| IL only                 | Yes                | 3     | 200       | 5         | Learns demo but poor generalization |
| IL + RL (sequential)    | Yes                | 5     | **9660**  | **40**    | Best performance                    |
| IL + RL + extra sensors | Yes                | 5     | 1047      | -         | Did not outperform baseline         |

## References

[1] Unity ML-Agents. [https://github.com/Unity-Technologies/ml-agents](https://github.com/Unity-Technologies/ml-agents).  
[2] Dhanoop Karunakaran. *Proximal Policy Optimization (PPO) – A Policy-Based Reinforcement Learning Algorithm*, 2020.  
[https://medium.com/intro-to-artificial-intelligence/proximal-policy-optimization-ppo-a-policy-based-reinforcement-learning-algorithm-3cf126a7562d](https://medium.com/intro-to-artificial-intelligence/proximal-policy-optimization-ppo-a-policy-based-reinforcement-learning-algorithm-3cf126a7562d).  
[3] Zoltán Lőrincz. *A Brief Overview of Imitation Learning*, 2019.  
[https://smartlabai.medium.com/a-brief-overview-of-imitation-learning-8a8a75c44a9c](https://smartlabai.medium.com/a-brief-overview-of-imitation-learning-8a8a75c44a9c).  
[4] Netron. *Netron App*.  
[https://netron.app](https://netron.app).  
[5] Thomas Simonini. *An Introduction to Unity ML-Agents*, 2020.  
[https://towardsdatascience.com/an-introduction-to-unity-ml-agents-6238452fcf4c](https://towardsdatascience.com/an-introduction-to-unity-ml-agents-6238452fcf4c).  
[6] Unity Technologies. *Unity Machine Learning Agents*.  
[https://unity.com/products/machine-learning-agents](https://unity.com/products/machine-learning-agents).  



### Acknowledgments

This project was developed in collaboration with **@Gioeleramondetti5** and **@noemidicicco**.




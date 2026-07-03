# 简介

本项目是通过[Tim Corey](https://www.youtube.com/watch?v=HalXZUHfKLA&list=PLLWMQd6PeGY3t63w-8MMIjIyYS7MsFcCi)的教程学习编写，并在此基础上改进的。

项目主题是记录篮球比赛信息，在学习的过程中我想要系统设计的全过程通过图的形式直观表现出来，于是发现学习并实践了软件 StarUML，逻辑设计的图正是用此软件绘制的。

我认为在一个项目的开发里，首先要将项目的 UI 在脑中刻画并绘制草图，然后根据草图绘制时序图，在绘制时序图的过程中同步跟进类图、ER图，在编程的表现上就是先绘制 UI，然后编写 UI 的逻辑代码，过程中同步类库，数据库（包括表和存储过程）。

项目就是创建比赛，比赛只有第一轮，每两个队可以进行第一轮的比赛，记录分数和赢家信息，如果一场比赛只有一个队，那么就轮空，创建完在浏览比赛信息的表单上记录分数信息和比赛信息展示。

本项目涉及的技术包括：

- Winform 桌面应用开发
  - 类库
  - Windows 窗体
- SqlServer 数据库
  - 创建表
  - 创建存储过程
- ORM
  - Dapper
- UML
  - 建模

UML 建模的 mdj 文件在 markdown 的同一目录下
# 逻辑设计
### UI 图

![](pic/designUML.png)

![](pic/design_codeUML.png)
### 时序图

![](pic/MainUML.png)

![](pic/LTUML.png)

![](pic/CTUML.png)

![](pic/CT-CAPUML.png)

![](pic/CT-CHTPUML.png)

![](pic/CT-CATUML.png)

![](pic/CAT-CAMUML.png)

![](pic/CAT-CHMUML.png)
### 类图

![](pic/CMUML.png)
### ER 图

![](pic/ERUML.png)
# 测试

第一个比赛有 4 队，无轮空

Tournament

```text
Tournament Name: Spring Cup
Entry Fee: 50
```

Teams / Players

- Team 1

```text
Team Name: Red Dragons

Players:

First Name: Jack
Last Name: Chen
Email: jack.chen@test.com
CellPhone: 13800000001

First Name: Leo
Last Name: Wang
Email: leo.wang@test.com
CellPhone: 13800000002
```

- Team 2

```text
Team Name: Blue Tigers

Players:

First Name: Mike
Last Name: Liu
Email: mike.liu@test.com
CellPhone: 13800000003

First Name: Tom
Last Name: Zhang
Email: tom.zhang@test.com
CellPhone: 13800000004
```

- Team 3

```text
Team Name: Green Eagles

Players:

First Name: Alan
Last Name: Zhao
Email: alan.zhao@test.com
CellPhone: 13800000005

First Name: Bob
Last Name: Sun
Email: bob.sun@test.com
CellPhone: 13800000006
```

- Team 4

```text
Team Name: Black Wolves

Players:

First Name: Eric
Last Name: Zhou
Email: eric.zhou@test.com
CellPhone: 13800000007

First Name: Kevin
Last Name: Wu
Email: kevin.wu@test.com
CellPhone: 13800000008
```

Prizes

```text
Place Number: 1
Place Name: Champion
Prize Amount: 500
Prize Percentage: 留空

Place Number: 2
Place Name: Runner Up
Prize Amount: 250
Prize Percentage: 留空
```

第二个比赛有 6 队，有轮空

Tournament

```text
Tournament Name: Summer League
Entry Fee: 80
```

Teams / Players

- Team 1

```text
Team Name: Fire Lions

Players:

First Name: Chris
Last Name: Lin
Email: chris.lin@test.com
CellPhone: 13800000009

First Name: David
Last Name: Huang
Email: david.huang@test.com
CellPhone: 13800000010
```

- Team 2

```text
Team Name: Ice Bears

Players:

First Name: Ryan
Last Name: Xu
Email: ryan.xu@test.com
CellPhone: 13800000011

First Name: Jason
Last Name: Ma
Email: jason.ma@test.com
CellPhone: 13800000012
```

- Team 3

```text
Team Name: Storm Hawks

Players:

First Name: Tony
Last Name: Guo
Email: tony.guo@test.com
CellPhone: 13800000013

First Name: Peter
Last Name: Luo
Email: peter.luo@test.com
CellPhone: 13800000014
```

- Team 4

```text
Team Name: Night Foxes

Players:

First Name: Frank
Last Name: Gao
Email: frank.gao@test.com
CellPhone: 13800000015

First Name: Henry
Last Name: Tang
Email: henry.tang@test.com
CellPhone: 13800000016
```

- Team 5

```text
Team Name: Silver Sharks

Players:

First Name: Andy
Last Name: Deng
Email: andy.deng@test.com
CellPhone: 13800000017

First Name: Lucas
Last Name: He
Email: lucas.he@test.com
CellPhone: 13800000018
```

- Team 6

```text
Team Name: Golden Bulls

Players:

First Name: Steve
Last Name: Yu
Email: steve.yu@test.com
CellPhone: 13800000019

First Name: Alex
Last Name: Fan
Email: alex.fan@test.com
CellPhone: 13800000020
```

Prizes

```text
Place Number: 1
Place Name: Champion
Prize Amount: 留空
Prize Percentage: 70

Place Number: 2
Place Name: Runner Up
Prize Amount: 留空
Prize Percentage: 30
```

![](pic/CreatePrize.png)

![](pic/CreateTeam.png)

![](pic/CreateTournament.png)

![](pic/Dashboard.png)

![](pic/Viewer.png)

![](pic/database.png)
# Gracias

Ivana Madueño
# Preface

这是一个练习C#构建WinForms程序的一个项目，项目来自[Timcorey](https://www.youtube.com/watch?v=HalXZUHfKLA&list=PLLWMQd6PeGY3t63w-8MMIjIyYS7MsFcCi)，根据教学视频的目录依次序构建标签学习
# 00 Intro
## NCAA 赛制

NCAA（美国大学体育协会）在每年3月举行“疯狂三月”篮球锦标赛，一共有68支球队，分别为32支各分区自动晋级的冠军和36支委员会挑选的“外卡”球队。美国一级篮球一共有32个分区，每个分区大概有8-16支大学球队，每个分区都会举办分区锦标赛，而冠军会自动获得NCAA全国赛资格。剩下36个名额由一个专门的委员会决定，他们通过综合实力选出有实力但没拿到分区冠军的球队，这就是外卡。

首先进行First Four（附加赛），一共有4场比赛，8支球队。其中四支球队是最弱的自动晋级队，委员会会对全部68队整体排序（1–68名），标记4只最弱自动晋级和4支最弱外卡，16号和11号都留两个名额用于附加赛，前四名为每个赛区的1号种子，5-8为2号种子，以此类推，假设4支最弱自动晋级队是A（整体第65名）、B（第66名）、C（第67名）、D（第68名），那么65vs68，66vs67，获胜的两支球队会成为16号种子。另外四只最弱的外卡也是同理，最后争夺11号种子。

- 然后进行64强正赛，一共有四个赛区，每个赛区16支球队。
- 第一轮（其中上面4个为上半区，下面4个为下半区）：
  - 1 vs 16
  - 4 vs 13
  - 5 vs 12
  - 8 vs 9
- 第二轮（其中上面2个为上半区，下面2个为下半区）：
  - (1/16) 胜者 vs (8/9) 胜者
  - (4/13) 胜者 vs (5/12) 胜者
  - (2/15) 胜者 vs (7/10) 胜者
  - (3/14) 胜者 vs (6/11) 胜者
- 第三轮
  - 上半区冠军 vs 上半区冠军
  - 下半区冠军 vs 下半区冠军
- 第四轮
  - 上半区冠军 vs 下半区冠军
- 最后赢得就是该赛区冠军，进入Final Four。

最后进行Final Four，4个赛区冠军在一个城市打，East vs West、South vs Midwest，胜者进入总决赛。
## 涉及 C# 技术

- 桌面应用开发框架
- 类库
- SQL数据库
- 文本文件存储
- 轻量级ORM（Dapper）
- 查询语法（Linq）
- 接口
- 电子邮件发送
- 事件
- VS调试
# 01 Initial Planning & 02 Overview Planning

- 需求：
  - 追踪比赛的球队和结果
  - 比赛中的多个竞争者
  - 制定比赛计划
  - 安排比赛
  - 单败出局的球队
  - 笑到最后的球队
- 问题：
  - 比赛可容纳多少选手，是可变的吗？
  - 参赛人数少于比赛的全部人数怎么处理？
  - 选手之间的比赛是随机的还是有序的？
  - 选手比赛的时间是随机的还是有序的？
  - 如果比赛是有序的，该如何安排？
  - 第二轮的时间可以在第一轮之前吗？
  - 系统需要存储分数还是判断谁赢？
  - 系统该有什么样的前端？
  - 数据存储在哪？
  - 系统能处理报名费、资金或其他支出吗？
  - 系统需要什么类型的报告？
  - 谁可以填写比赛的结果？
  - 系统是否有不同权限的访问等级？
  - 系统是否应该告知用户即将进行的比赛？
  - 是否每个人都可以使用这个程序？
# 03 Data Design

- Team
  - TeamMembers(List<Person>)
  - TeamName(string)
- Person
  - FirstName(string)
  - LastName(string)
  - EmailAddress(string)
  - CellphoneNumber(string)
- Tournament
  - TournamentName(string)
  - EntryFee(decimal)
  - EnteredTeams(List<Team>)
  - Prizes(List<Prize>)
  - Rounds(List<List<Matchup>>)
- Prize
  - PlaceNumber(int)
  - PlaceName(string)
  - PrizeAmount(decimal)
  - PrizePercentage(double)
- Matchup
  - Entries(List<MatchupEntry>)
  - Winner(Team)
  - MatchupRound(int)
- MatchupEntry
  - TeamCompeting(Team)
  - Score(double)
  - ParentMatchup(Marchup)
# 04 User Interface Design & 05 Logic Planning

![](./pic/tournament.PNG)

![](./pic/createTour.PNG)

![](./pic/creatTeam.JPG)

![](./pic/creatPrize.JPG)

![](./pic/dashboard.PNG)
# 06 Class Library Creation

创建类库TrackerLibrary

- MatchupEntryModel.cs
  - 参与比赛的队伍、得分、上一场比赛
- MatchupModel.cs
  - 比赛信息、胜利队伍、轮次
- PersonModel.cs
  - 姓、名、邮箱地址、电话
- PrizeModel.cs
  - Id、名次、名次名称、奖金金额、奖金百分比
  - 构造函数：UI里TextBox输入的string转换为对应数据
- TeamModel.cs
  - 团队成员、团队名称
- TournamentModel.cs
  - 比赛名称、报名费、参赛队伍、奖项、比赛轮次
# 07 Form Building

设计表单的UI界面，包括了Label、TextBox、Button、GroupBox、ListBox、ComboBox等
# 08 SQL Database Design

![](./pic/data.png)

该项目使用SSMS可视化管理SQL Server数据库
# 09 Prize Form Wire Up & 10 SQL Connection & 11 Text Connection

![](./pic/CreatePrizeArchitectureView.png)

1. 在Program.cs启动程序运行，打开CreatePrizeForm的UI界面，其中包括了需要输入的四个TextBox和一个点击按钮Create Prize，当输好内容点击创建时会触发CreatePrizeForm.cs的事件createPrizeButton_Click，首先会判定输入的内容是否合规（Place Number的值能转换为整型且不能小于1、Place Name的长度不能为0、Prize Amount的值能转换为deciaml且不能小于等于0、Przie Percentage的值能转换为double且在0到100之间）。如果合规，创建一个PrizeModel对象存储数据，然后遍历静态泛型列表Connections，调用函数，最后将UI界面TextBox的值改回默认值。如果不合理弹出重试提醒的消息框

2. SqlConnector.cs继承IDataConnection.cs接口，实现CreatePrzie方法。使用轻量级ORM Dapper连接sqlserver数据库，创建临时对象p作为存储容器，执行dbo.spPrizes_Insert存储过程将临时变量存储进数据库

3. TextConnector.cs继承IDataConnection.cs接口，实现CreatePrzie方法。TextConnectorProcessor.cs为TextConnector.cs提供扩展方法，绑定某个位置的csv，然后更新数据，将传入的PrizeModel对象加入泛型列表，最后覆盖原csv文件
# 12-14 Create Team Form
# Blazor 参数传递快速入门指南

## 🚀 5分钟快速上手

### 1. 运行项目
```bash
cd DataBinding
dotnet run
```

### 2. 访问演示页面
- 基础演示: `https://localhost:5001/parameter-demo`
- 高级演示: `https://localhost:5001/advanced-demo`

## 🎯 核心要点速览

### ❌ 错误做法（不要这样做）
```razor
<!-- 直接修改传入参数 - 危险！ -->
<input @bind="Person.Name" />

@code {
    [Parameter] public Person Person { get; set; }
    
    private void Save() {
        // Person 对象被直接修改了！
        OnSave.InvokeAsync();
    }
}
```

### ✅ 正确做法（推荐）
```razor
<!-- 使用本地副本 - 安全！ -->
<input @bind="localPerson.Name" />

@code {
    private Person localPerson = new();
    
    [Parameter] public Person Person { get; set; }
    [Parameter] public EventCallback<Person> OnPersonChanged { get; set; }
    
    private async Task Save() {
        // 创建新实例返回
        var updated = new Person { Name = localPerson.Name };
        await OnPersonChanged.InvokeAsync(updated);
    }
}
```

## 🔍 关键差异

| 方面 | 错误做法 | 正确做法 |
|------|----------|----------|
| 数据修改 | 直接修改参数 | 修改本地副本 |
| 数据返回 | 无返回机制 | 通过事件回调返回新实例 |
| 副作用 | 影响父组件 | 保持隔离 |
| 可控性 | 难以控制 | 父组件完全控制 |

## 💡 记住这几点

1. **参数是只读的** - 永远不要直接修改 `[Parameter]` 属性
2. **使用本地状态** - 在组件内部维护编辑状态
3. **通过事件通信** - 用 `EventCallback` 通知父组件变更
4. **返回新实例** - 创建新的对象实例而不是修改现有对象

## 🔄 完整流程

```
父组件数据 → 参数传递 → 子组件本地副本 → 用户编辑 → 事件回调 → 父组件更新 → 新数据传回
```

这样就实现了安全、可控的单向数据流！

# Blazor 参数传递课程快速开始指南

## 🚀 5分钟快速准备

### 环境要求
- .NET 8.0 或更高版本
- 支持 Blazor WebAssembly 的浏览器
- Visual Studio Code 或 Visual Studio

### 启动演示应用
```bash
# 克隆或下载项目后执行
cd BlazorClass
dotnet run --project DataBinding --urls "http://localhost:5300"
```

访问 http://localhost:5300 查看演示应用

## 📊 课程流程图

```
开场介绍 (5分钟)
    ↓
基础概念讲解 (15分钟)
    ↓
代码演示1: 基础正确示例 (10分钟)
    ↓
代码演示2: 正误对比 (15分钟)
    ↓
学员练习时间 (15分钟)
    ↓
高级技巧分享 (10分钟)
    ↓
Q&A 和总结 (10分钟)
```

## 🎯 关键演示点

### 1. 基础演示页面 (`/person-editor`)
**重点展示：**
- 参数的正确定义方式
- 本地副本的使用
- EventCallback 的实现

**引导问题：**
- 为什么要使用本地副本？
- EventCallback 解决了什么问题？

### 2. 对比演示页面 (`/parameter-demo`)
**重点展示：**
- 正确 vs 错误实现的直观对比
- 实时数据状态监控
- 操作日志的功能

**互动环节：**
- 让学员指出错误示例的问题
- 讨论两种方式的差异

### 3. 高级演示页面 (`/advanced-demo`)
**重点展示：**
- 复杂业务场景的处理
- 批量操作的支持
- 系统状态的可视化

## 💡 教学技巧

### 开场技巧
```
"想象一下，如果组件可以直接修改传给它的数据会发生什么？
今天我们就来学习如何避免这种混乱！"
```

### 关键概念解释
使用生活化比喻：
- **参数就像借来的书** - 你可以阅读但不能涂改
- **EventCallback就像还书时的通知** - 告诉拥有者书的状态变化
- **本地副本就像笔记** - 你可以在上面随意记录想法

### 常见问题预判
1. **"为什么要这么复杂？直接修改不更快吗？"**
   → 解释维护性和可预测性的价值

2. **"小项目也需要这样吗？"**
   → 强调养成好习惯的重要性

3. **"有没有更简单的方案？"**
   → 介绍状态管理库作为扩展话题

## 🛠️ 实用工具

### 代码模板
提供给学员的基础代码框架：

```csharp
// 正确的参数处理模板
[Parameter]
public YourModel Data { get; set; }

[Parameter]
public EventCallback<YourModel> OnDataChanged { get; set; }

private YourModel localData;

protected override void OnParametersSet()
{
    // TODO: 初始化本地副本
}

private async Task HandleSave()
{
    // TODO: 通过回调通知变化
}
```

### 检查清单
学员可以用来自查代码质量：

- [ ] 参数是否标记为 `[Parameter]`
- [ ] 是否使用了本地副本来避免直接修改
- [ ] 是否通过 EventCallback 进行通信
- [ ] 参数变化时是否有适当的处理逻辑
- [ ] 组件是否遵循单向数据流原则

## 📱 课堂互动建议

### 小组讨论题目
1. "在你的项目中遇到过参数传递的问题吗？"
2. "比较这两种方式的优缺点"
3. "设计一个需要复杂参数交互的组件场景"

### 实时编码挑战
让学员现场修改错误示例代码，然后运行验证结果。

## 🎯 课程收获总结

学员应该带走的三个关键点：
1. **理解原理** - 知道为什么这样做
2. **掌握模式** - 能够正确实现
3. **养成习惯** - 在实践中持续应用

---
**提示：保持演示的节奏感，多与学员互动，让抽象的概念变得具体可感！** 🌟
# Roc.Admin
基于C#+.Net10+Dapper+PostgreSql+Soybean-Admin-Vue的DDD领域驱动微服务后台管理框架, 内置用户权限管理、日志、代码生成 等模块,可根据需要新增模块.

#### 调用流向是：表现层（Roc.Admin.WebApi） → 应用层（Roc.Admin.Application） → 领域层（Roc.Admin.Domain） ↔ 基础设施层（Roc.Admin.Infrastructure）

### 📁 各项目详解与文件夹结构

#### 1. **表现层**

- **项目类型**：`ASP.NET Core Web API` 或 `Blazor Web App`。

- **项目名称**：`Roc.Admin.WebApi`

- **建议的文件夹结构**：

  text

  ```
  Roc.Admin.Admin.WebApi/
  ├── Controllers/          # API控制器
  │   └── OrdersController.cs
  ├── Endpoints/            # 【可选】使用Minimal API时的端点定义
  ├── Middlewares/          # 自定义中间件（如异常处理）
  ├── Filters/              # 动作过滤器
  ├── Program.cs            # 主程序入口
  └── appsettings.json      # 配置文件
  ```
- **关键点**：此项目**引用`Application`和`SharedKernel`项目**，是启动项目。

#### 2. **应用层**

- **项目类型**：`.NET Core` 类库。

- **项目名称**：`Roc.Admin.Application`

- **必须包含的文件夹**：

  text

  ```
  Roc.Admin.Application/
  ├── Features/            # 【推荐】按功能组织
  │   ├── Orders/
  │   │   ├── Commands/
  │   │   │   ├── CreateOrder/
  │   │   │   │   ├── CreateOrderCommand.cs
  │   │   │   │   ├── CreateOrderCommandHandler.cs
  │   │   │   │   └── CreateOrderCommandValidator.cs
  │   │   │   └── CancelOrder/
  │   │   ├── Queries/
  │   │   │   └── GetOrderById/
  │   │   │       ├── GetOrderByIdQuery.cs
  │   │   │       └── GetOrderByIdQueryHandler.cs
  │   │   └── DTOs/        # 该功能专用的DTO
  │   └── Products/        # 另一个功能模块
  ├── Common/
  │   ├── Behaviors/       # MediatR管道行为（日志、验证、事务）
  │   ├── Interfaces/      # 应用层通用接口（如IEmailService）
  │   ├── Mappings/        # AutoMapper配置
  │   └── Exceptions/      # 应用层异常
  ├── DomainEventHandlers/ # 领域事件处理程序
  └── DependencyInjection.cs # 此层的服务注册扩展方法你的产品。
  ```
- **关键点**：此项目**引用`Domain`、`Infrastructure`和`SharedKernel`项目**，使用 **MediatR** 实现CQRS是当前主流模式。

#### 3. **领域层**

- **项目类型**：`.NET Standard` 类库 或 `.NET Core` 类库。

- **项目名称**：`Roc.Admin.Domain`

- **必须包含的文件夹**：

  text

  ```
  Roc.Admin.Domain/
  ├── Aggregates/           # 聚合根
  │   └── OrderAggregate/
  │       ├── Order.cs
  │       ├── OrderItem.cs
  │       └── OrderStatus.cs
  ├── Entities/             # 非聚合根的实体（如果存在）
  ├── ValueObjects/         # 值对象
  │   └── Address.cs
  ├── DomainEvents/         # 领域事件定义
  │   └── OrderPlacedDomainEvent.cs
  ├── Services/             # 领域服务接口
  │   └── IOrderDomainService.cs
  ├── Repositories/         # 仓储接口
  │   └── IOrderRepository.cs
  ├── Specifications/       # 规约模式
  ├── Exceptions/           # 领域异常
  └── Enums/                # 领域相关的枚举
  ```
- **关键点**：此项目**引用`SharedKernel`项目**，是解决方案的核心。

#### 4. **基础设施层**

- **项目类型**：`.NET Core` 类库。

- **项目名称**：`Roc.Admin.Infrastructure`

- **必须包含的文件夹**：

  text

  ```
  Roc.Admin.Infrastructure/
  ├── Persistence/          # 数据持久化
  │   ├── Contexts/         # DbContext
  │   ├── Configurations/   # EF Core实体配置
  │   ├── Migrations/       # 数据迁移
  │   └── Repositories/     # 仓储的具体实现
  ├── ExternalServices/     # 外部服务客户端（如支付、短信）
  ├── Messaging/            # 消息队列实现
  ├── Identity/             # 身份认证实现
  ├── FileStorage/          # 文件存储实现
  ├── Caching/              # 缓存实现
  └── DependencyInjection.cs # 此层的服务注册扩展方法
  ```
- **关键点**：此项目**引用`Domain`和`SharedKernel`项目**，并实现其中定义的接口。

#### 5. **共享内核**

- **项目类型**：`.NET Standard` 类库。
- **项目名称**：`Roc.Admin.SharedKernel`
- **包含内容**：多个限界上下文共享的基类、工具、通用枚举、扩展方法等。
- **关键点**：此项目**不依赖任何其他项目**，可被其他项目引用。

#### **内部结构**

- 表现层  
  1、控制器-class ProductController : ControllerBase  
  2、Web页面  
  3、WebMVC
- 应用层  
  1、应用服务 AppService:  
  服务接口-interface IProductAppService  
  服务接口实现-class ProductAppService : IProductAppService  
  2、数据传输对象Dto:  
  3、工作单元UnitofWork:事务
- 领域层  
  // 实体描述[实体抽象]  
  1、仓储模型实体类(Entity):Product 和 ProductImageju  
  2、聚合(Aggregate)和聚合根(Aggregate Root):Product聚合根 ProductImage实体  
  3、值对象(value object):没有Id的实体,根据其他某个和多个实体中的属性抽象而来  
  // 实体操作描述[实体操作抽象]  
  4、仓储接口(IProductRepository):操作实体接口[聚合根]-(Product中包含ProductImage,添加ProductImage是也传递Product)  
  5、领域服务(Domain Service):操作实体逻辑[操作实体接口]  
  6、规约(specification):操作实体的条件,实现复用    
  7、领域事件(Domain Event):操作实体[聚合根]产生的事件-不常用
- 基础设施层  
  1、通用数据操作:efcore mongodb redis es...
  DB上下文-class EbusinuessContext : DbContext  
  仓储实现-class ProductRepository : IProductRepository  
  2、通用操作:通用异常、通用验证、通用结果、rabbitmg操作、动态连接字符串

- 应用服务AppService和领域层服务DomainService的区别

| 对比维度         | 应用层服务 (Application Service)         | 领域层服务 (Domain Service)                                  |
| ---------------- | ---------------------------------------- | ------------------------------------------------------------ |
| 核心职责         | 用例编排、事务协调、防腐                 | 实现核心、无状态的领域逻辑                                   |
| 所属分层         | 应用层                                   | 领域层                                                       |
| 依赖注入         | 可注入仓储、领域服务、外部服务客户端等。 | 只能注入其他领域对象（实体、值对象、仓储接口、其他领域服务）。 |
| 是否包含业务规则 | 否。它协调规则执行，但自身不包含规则。   | 是。它本身就是业务规则的载体。                               |
| 方法参数与返回   | 接收DTO/Command，返回DTO。               | 接收领域对象（实体、值对象），返回领域对象或原始类型。       |
| 典型命名         | XXXAppService (如 ProductAppService)     | XXXDomainService 或 XXXService (如 ProductDomainService)     |
| 一个具体例子     | “创建订单”这个用例的完整流程。           | “计算一笔订单的税费”这个复杂的、需要访问外部税率规则的业务计算。 |

- 执行流程
  简单理解: 用户→weiapi→应用层→领域层→基础设施层→数据库  
  精确理解: 用户 → Web API → 应用层 → 领域层（执行业务逻辑，委托基础设施层）→ 数据库
```text
  sequenceDiagram
  participant U as 用户
  participant C as WebAPI Controller
  participant A as 应用层服务 (ProductAppService)
  participant D as 领域层 (Product 实体)
  participant DS as 领域服务 (可选)
  participant I as 基础设施层 (ProductRepository)
  participant DB as 数据库

  U->>C: 1. HTTP POST /api/products
  C->>A: 2. 转换并调用 appService.Create(command)
  A->>D: 3.1 调用 Product.Create(...)<br>（创建领域实体）
  A->>DS: 3.2 调用 domainService.Calculate(...)<br>（如需复杂逻辑）
  D-->>A: 返回 Product 实例
  A->>I: 4. 调用 _repository.AddAsync(product)
  I->>DB: 5. 执行 INSERT SQL
  DB-->>I: 确认
  I-->>A: 返回
  A-->>C: 6. 返回 ProductDto
  C-->>U: 7. HTTP 200 + JSON
```
- 执行流程总结  
  要理解流程中的“委托”关系：领域层在执行逻辑时，如果需要持久化数据，是通过接口调用基础设施层，而不是流程“流经”它。  
  可以理解为：应用层把任务交给了领域层，领域层在处理中可能需要仓库，于是应用层（或领域层通过依赖注入）调用了基础设施层的仓库实现。
  返回路径的差异：数据从数据库返回时，不直接流回领域层。基础设施层的仓储实现从数据库获取数据后，会重建为领域实体，直接返回给应用层或领域层调用方。

- 更精确的执行流程总结：  
  请求方向：用户指令穿过表现层、应用层，到达并激活领域层，领域层的工作可能触发基础设施层执行具体操作。
  返回方向：基础设施层获取原始数据并重建为领域实体，返回给应用层，应用层将其转换为DTO，最后由表现层输出。
  这个“穿针引线”的过程，正是DDD架构保持领域层纯粹性和可测试性的关键。
USE [DepartmentEmployeeDB_Test]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Update]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_Update]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Insert]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_Insert]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetPaged]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_GetPaged]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetById]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_GetById]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetAll]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Delete]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Employee_Delete]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Update]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_Update]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Insert]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_Insert]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetPaged]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_GetPaged]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetById]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_GetById]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetAll]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Delete]    Script Date: 02-01-2027 9.36.30 PM ******/
DROP PROCEDURE [dbo].[sp_Department_Delete]
GO
/****** Object:  Table [dbo].[Employee]    Script Date: 02-01-2027 9.36.30 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employee]') AND type in (N'U'))
DROP TABLE [dbo].[Employee]
GO
/****** Object:  Table [dbo].[Department]    Script Date: 02-01-2027 9.36.30 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Department]') AND type in (N'U'))
DROP TABLE [dbo].[Department]
GO
/****** Object:  Table [dbo].[Department]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Department](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](5) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](100) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedBy] [nvarchar](50) NOT NULL,
	[CreatedDate] [datetime2](7) NOT NULL,
	[UpdatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime2](7) NULL,
 CONSTRAINT [PK_Department] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Employee]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employee](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](10) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Mobile] [nvarchar](15) NULL,
	[Salary] [decimal](18, 2) NOT NULL,
	[JoiningDate] [datetime2](7) NOT NULL,
	[DepartmentId] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedBy] [nvarchar](50) NOT NULL,
	[CreatedDate] [datetime2](7) NOT NULL,
	[UpdatedBy] [nvarchar](50) NULL,
	[UpdatedDate] [datetime2](7) NULL,
 CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Department] ON 
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (1, N'Tfb73', N'Updated Test Department', N'Updated Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T22:27:02.0000000' AS DateTime2), N'UnitTest', CAST(N'2027-01-02T15:56:23.8500000' AS DateTime2))
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (2, N'Tb370', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:01:43.7333333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (4, N'T3177', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:01:56.7666667' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (6, N'T6ceb', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:02:06.4533333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (8, N'T1d26', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:09:15.6533333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (10, N'T2d54', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:15:47.3500000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (12, N'Tf040', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:28:32.5833333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (14, N'Ta027', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2026-12-31T17:31:26.2866667' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (16, N'Tfcf0', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2027-01-02T13:14:43.5233333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (18, N'Tbc02', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2027-01-02T13:18:22.6900000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (20, N'T08ac', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2027-01-02T15:54:12.3400000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Department] ([Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (22, N'T060d', N'Test Department', N'Repository Test', 1, N'UnitTest', CAST(N'2027-01-02T15:56:23.8566667' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[Department] OFF
GO
SET IDENTITY_INSERT [dbo].[Employee] ON 
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (1, N'E3ce6', N'Updated Test Employee', N'updated95e7753d949343b8be691b1fd0f13c28@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2026-12-31T23:01:26.1700000' AS DateTime2), N'UnitTest', CAST(N'2027-01-02T21:26:23.8533333' AS DateTime2))
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (2, N'Db575', N'Delete Test Employee', N'delete32347728ff284fa0aa0ba23b7e2afdbb@gmail.com', N'9876543210', CAST(20000.00 AS Decimal(18, 2)), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2026-12-31T23:01:26.4800000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (3, N'Ed27d', N'Test Employee', N'test38d3b9a4c19a4988b18e0c99844fd3f5@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:44:43.3700000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (4, N'De77e', N'Delete Test Employee', N'delete57f5af7207064a548c89029368e61f95@gmail.com', N'9876543210', CAST(20000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:44:43.6433333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (5, N'Eefa2', N'Test Employee', N'test6c3438bc66df41ea94947af265cfe933@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:48:22.5300000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (6, N'Defa6', N'Delete Test Employee', N'delete1e64feddf8e04fe386cb2d22d55104af@gmail.com', N'9876543210', CAST(20000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:48:22.8500000' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (7, N'E0c00', N'Test Employee', N'test2f5d2ab0014f464e9970fdf48da8b964@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:50:50.6066667' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (8, N'Dd8a4', N'Delete Test Employee', N'delete30053baa8d9f48fbb60adfb607cf9d9b@gmail.com', N'9876543210', CAST(20000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T18:51:00.0933333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (9, N'Eeffa', N'Test Employee', N'testf285762ecf984f6a8646303506f44d56@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T20:15:57.9733333' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (12, N'Ef274', N'Test Employee', N'testf2c9bbacf1fd4b79b5349ebefeff7553@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T21:24:12.3466667' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[Employee] ([Id], [Code], [Name], [Email], [Mobile], [Salary], [JoiningDate], [DepartmentId], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]) VALUES (14, N'Eb489', N'Test Employee', N'testb643a4b085574defbd76b031e1ec3d1a@gmail.com', N'9876543210', CAST(25000.00 AS Decimal(18, 2)), CAST(N'2027-01-02T00:00:00.0000000' AS DateTime2), 1, 1, N'UnitTest', CAST(N'2027-01-02T21:26:23.8666667' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[Employee] OFF
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Delete]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_Delete]
                        @Id INT
                    AS
                    BEGIN
                        DELETE FROM [dbo].[Department]
                        WHERE [Id] = @Id;

                        SELECT @@ROWCOUNT;
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetAll]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_GetAll]
                    AS
                    BEGIN
                        SELECT [Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]
                        FROM [dbo].[Department]
                        WHERE [IsActive] = 1
                        ORDER BY [Id];
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetById]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_GetById]
                        @Id INT
                    AS
                    BEGIN
                        SELECT [Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate]
                        FROM [dbo].[Department]
                        WHERE [Id] = @Id;
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_GetPaged]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_GetPaged]
                        @Code NVARCHAR(5) = NULL,
                        @Name NVARCHAR(50) = NULL,
                        @IsActive BIT = NULL,
                        @PageNumber INT = 1,
                        @PageSize INT = 10
                    AS
                    BEGIN
                        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

                        DECLARE @TotalRecords INT;
                        SELECT @TotalRecords = COUNT(*)
                        FROM [dbo].[Department]
                        WHERE (IsActive = ISNULL(@IsActive, IsActive) OR @IsActive IS NULL)
                          AND (Code LIKE ISNULL(@Code, Code) OR @Code IS NULL)
                          AND (Name LIKE ISNULL(@Name, Name) OR @Name IS NULL);

                        SELECT [Id], [Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate], @TotalRecords as TotalRecords
                        FROM [dbo].[Department]
                        WHERE (IsActive = ISNULL(@IsActive, IsActive) OR @IsActive IS NULL)
                          AND (Code LIKE ISNULL(@Code, Code) OR @Code IS NULL)
                          AND (Name LIKE ISNULL(@Name, Name) OR @Name IS NULL)
                        ORDER BY [Id]
                        OFFSET @Offset ROWS
                        FETCH NEXT @PageSize ROWS ONLY;
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Insert]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_Insert]
                        @Code NVARCHAR(5),
                        @Name NVARCHAR(50),
                        @Description NVARCHAR(100) = NULL,
                        @CreatedBy NVARCHAR(50)
                    AS
                    BEGIN
                        INSERT INTO [dbo].[Department] ([Code], [Name], [Description], [IsActive], [CreatedBy], [CreatedDate])
                        VALUES (@Code, @Name, @Description, 1, @CreatedBy, GETUTCDATE());

                        SELECT CAST(SCOPE_IDENTITY() as int);
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Department_Update]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    CREATE PROCEDURE [dbo].[sp_Department_Update]
                        @Id INT,
                        @Code NVARCHAR(5),
                        @Name NVARCHAR(50),
                        @Description NVARCHAR(100) = NULL,
                        @IsActive BIT,
                        @UpdatedBy NVARCHAR(50) = NULL
                    AS
                    BEGIN
                        UPDATE [dbo].[Department]
                        SET [Code] = @Code,
                            [Name] = @Name,
                            [Description] = @Description,
                            [IsActive] = @IsActive,
                            [UpdatedBy] = @UpdatedBy,
                            [UpdatedDate] = GETUTCDATE()
                        WHERE [Id] = @Id;

                        SELECT @@ROWCOUNT;
                    END
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Delete]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Employee_Delete]
(
    @Id INT
)
AS
BEGIN
    DELETE FROM dbo.Employee
    WHERE Id = @Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetAll]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Employee_GetAll]
AS
BEGIN
    SELECT
        Id,
        Code,
        Name,
        Email,
        Mobile,
        Salary,
        JoiningDate,
        DepartmentId,
        IsActive,
        CreatedBy,
        CreatedDate,
        UpdatedBy,
        UpdatedDate
    FROM dbo.Employee
    ORDER BY Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetById]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Employee_GetById]
(
    @Id INT
)
AS
BEGIN
    SELECT
        Id,
        Code,
        Name,
        Email,
        Mobile,
        Salary,
        JoiningDate,
        DepartmentId,
        IsActive,
        CreatedBy,
        CreatedDate,
        UpdatedBy,
        UpdatedDate
    FROM dbo.Employee
    WHERE Id = @Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_GetPaged]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Employee_GetPaged]
(
    @Code VARCHAR(10) = NULL,
    @Name VARCHAR(50) = NULL,
    @Email VARCHAR(100) = NULL,
    @DepartmentId INT = NULL,
    @IsActive BIT = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 10
)
AS
BEGIN
    SET NOCOUNT ON;

    IF (@PageNumber <= 0) SET @PageNumber = 1;
    IF (@PageSize <= 0) SET @PageSize = 10;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT
        Id,
        Code,
        Name,
        Email,
        Mobile,
        Salary,
        JoiningDate,
        DepartmentId,
        IsActive,
        CreatedBy,
        CreatedDate,
        UpdatedBy,
        UpdatedDate,
        COUNT(*) OVER() AS TotalRecords
    FROM dbo.Employee
    WHERE
        (@Code IS NULL OR Code LIKE '%' + @Code + '%')
        AND (@Name IS NULL OR Name LIKE '%' + @Name + '%')
        AND (@Email IS NULL OR Email LIKE '%' + @Email + '%')
        AND (@DepartmentId IS NULL OR DepartmentId = @DepartmentId)
        AND (@IsActive IS NULL OR IsActive = @IsActive)
    ORDER BY Id ASC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Insert]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO
CREATE   PROCEDURE [dbo].[sp_Employee_Insert]
(
	@Code VARCHAR(10),
	@Name VARCHAR(50),
	@Email VARCHAR(100),
	@Mobile VARCHAR(15),
	@Salary DECIMAL(18,2),
	@JoiningDate DATE,
	@DepartmentId INT,
	@CreatedBy VARCHAR(50)
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO dbo.Employee
	(
		Code,
		Name,
		Email,
		Mobile,
		Salary,
		JoiningDate,
		DepartmentId,
		IsActive,
		CreatedBy,
		CreatedDate
	)
	OUTPUT INSERTED.Id
	VALUES
	(
		@Code,
		@Name,
		@Email,
		@Mobile,
		@Salary,
		@JoiningDate,
		@DepartmentId,
		1,
		@CreatedBy,
		GETDATE()
	);
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Employee_Update]    Script Date: 02-01-2027 9.36.30 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Employee_Update]
(
    @Id INT,
    @Code VARCHAR(10),
    @Name VARCHAR(50),
    @Email VARCHAR(100),
    @Mobile VARCHAR(15),
    @Salary DECIMAL(18,2),
    @JoiningDate DATE,
    @DepartmentId INT,
    @IsActive BIT,
    @UpdatedBy VARCHAR(50)
)
AS
BEGIN
    UPDATE dbo.Employee
    SET
        Code = @Code,
        Name = @Name,
        Email = @Email,
        Mobile = @Mobile,
        Salary = @Salary,
        JoiningDate = @JoiningDate,
        DepartmentId = @DepartmentId,
        IsActive = @IsActive,
        UpdatedBy = @UpdatedBy,
        UpdatedDate = GETDATE()
    WHERE Id = @Id;
END;
GO

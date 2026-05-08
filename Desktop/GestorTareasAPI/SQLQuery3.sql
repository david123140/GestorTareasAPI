-- Tabla de Estados
CREATE TABLE Estado (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL
);

-- Tabla de Prioridades
CREATE TABLE Prioridad (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL
);

-- Tabla de Categorias
CREATE TABLE Categoria (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL
);

-- Tabla de Usuarios
CREATE TABLE Usuario (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FechaCreacion DATETIME DEFAULT GETDATE()
);

-- Tabla de Tareas
CREATE TABLE Tarea (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UsuarioId INT NOT NULL,
    EstadoId INT NOT NULL,
    PrioridadId INT NOT NULL,
    CategoriaId INT NOT NULL,
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(500),
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaVencimiento DATETIME,
    FOREIGN KEY (UsuarioId) REFERENCES Usuario(Id),
    FOREIGN KEY (EstadoId) REFERENCES Estado(Id),
    FOREIGN KEY (PrioridadId) REFERENCES Prioridad(Id),
    FOREIGN KEY (CategoriaId) REFERENCES Categoria(Id)
);

-- Datos iniciales
INSERT INTO Estado (Nombre) VALUES ('Pendiente'), ('En curso'), ('Terminada');
INSERT INTO Prioridad (Nombre) VALUES ('Baja'), ('Media'), ('Alta');
INSERT INTO Categoria (Nombre) VALUES ('Personal'), ('Trabajo'), ('Estudio');
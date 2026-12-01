CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    Rol NVARCHAR(20) NOT NULL CHECK (Rol IN ('Maestro','Estudiante'))
);

CREATE TABLE Notas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Materia NVARCHAR(100) NOT NULL,
    Nota1 DECIMAL(4,2) NOT NULL CHECK (Nota1 BETWEEN 0 AND 10),
    Nota2 DECIMAL(4,2) NOT NULL CHECK (Nota2 BETWEEN 0 AND 10),
    Nota3 DECIMAL(4,2) NOT NULL CHECK (Nota3 BETWEEN 0 AND 10),
    Promedio AS CAST((Nota1 + Nota2 + Nota3) / 3.0 AS DECIMAL(4,2)) PERSISTED
);

INSERT INTO Usuarios (Nombre, Password, Rol) VALUES
('maestro', '1234', 'Maestro'),
('Edwin', '1234', 'Estudiante');

INSERT INTO Notas (Nombre, Materia, Nota1, Nota2, Nota3) VALUES
('Edwin', 'Programación I', 8.5, 9.0, 7.5),
('Edwin', 'Base de Datos I', 9.0, 8.0, 10.0);
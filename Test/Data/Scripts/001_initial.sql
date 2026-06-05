CREATE TABLE IF NOT EXISTS Eventos (
	evento_id INTEGER PRIMARY KEY AUTOINCREMENT,
	nombre TEXT NOT NULL,
	descripcion TEXT NOT NULL,
	fecha TEXT NOT NULL,
	ubicacion TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Clientes (
	cliente_id INTEGER PRIMARY KEY AUTOINCREMENT,
	nombre TEXT NOT NULL,
	apellido TEXT NOT NULL,
	email TEXT NOT NULL,
	telefono TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Reservaciones (
	reservacion_id INTEGER PRIMARY KEY AUTOINCREMENT,
	evento_id INTEGER NOT NULL,
	cliente_id INTEGER NOT NULL,
	fecha_reservacion TEXT NOT NULL,
	cantidad_personas INTEGER NOT NULL,
	FOREIGN KEY (evento_id) REFERENCES Eventos (evento_id),
	FOREIGN KEY (cliente_id) REFERENCES Clientes (cliente_id)
);

INSERT INTO Eventos (nombre, descripcion, fecha, ubicacion)
SELECT 'Conferencia .NET', 'Evento técnico de introducción a .NET 10.', '2026-08-20', 'Centro de Convenciones'
WHERE NOT EXISTS (SELECT 1 FROM Eventos);

INSERT INTO Eventos (nombre, descripcion, fecha, ubicacion)
SELECT 'Taller de UX', 'Sesión breve sobre experiencia de usuario.', '2026-09-05', 'Sala Creativa'
WHERE (SELECT COUNT(1) FROM Eventos) = 1;

INSERT INTO Clientes (nombre, apellido, email, telefono)
SELECT 'Ana', 'García', 'ana@example.com', '555-1000'
WHERE NOT EXISTS (SELECT 1 FROM Clientes);

INSERT INTO Clientes (nombre, apellido, email, telefono)
SELECT 'Luis', 'Pérez', 'luis@example.com', '555-2000'
WHERE (SELECT COUNT(1) FROM Clientes) = 1;

INSERT INTO Reservaciones (evento_id, cliente_id, fecha_reservacion, cantidad_personas)
SELECT
	(SELECT evento_id FROM Eventos ORDER BY evento_id LIMIT 1),
	(SELECT cliente_id FROM Clientes ORDER BY cliente_id LIMIT 1),
	'2026-01-15',
	2
WHERE NOT EXISTS (SELECT 1 FROM Reservaciones);

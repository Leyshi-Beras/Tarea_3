CREATE DATABASE crud_productos_db;

USE crud_productos_db;

CREATE TABLE productos (
    id INT NOT NULL IDENTITY PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    stock INT NOT NULL
);
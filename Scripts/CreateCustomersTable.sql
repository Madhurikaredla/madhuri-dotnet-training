CREATE TABLE IF NOT EXISTS customers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    email VARCHAR(55) NOT NULL UNIQUE,
    phone VARCHAR(30),
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);


CREATE UNIQUE INDEX IF NOT EXISTS ix_customers_email
ON customers (email);

CREATE UNIQUE INDEX IF NOT EXISTS ix_customers_phone
ON customers (phone);

INSERT INTO customers (name, email, phone)
VALUES
('John Doe', 'john@example.com', '123-456-7890'),
('Jane Smith', 'jane@example.com', '098-765-4321'),
('Bob Johnson', 'bob@example.com', '555-123-4567');

select * from customers;
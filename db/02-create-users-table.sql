-- Create Users table in task-manager schema
CREATE TABLE IF NOT EXISTS "task-manager"."Users" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Username" VARCHAR(50) UNIQUE NOT NULL,
    "Email" VARCHAR(100) UNIQUE NOT NULL,
    "PasswordHash" VARCHAR(255) NOT NULL,
    "FirstName" VARCHAR(50),
    "LastName" VARCHAR(50),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE
);

-- Create indexes for performance
CREATE INDEX IF NOT EXISTS idx_users_username ON "task-manager"."Users"("Username");
CREATE INDEX IF NOT EXISTS idx_users_email ON "task-manager"."Users"("Email");
CREATE INDEX IF NOT EXISTS idx_users_isactive ON "task-manager"."Users"("IsActive");

-- Insert a test user (password: Admin@123)
-- Password hash generated using BCrypt with 12 rounds
INSERT INTO "task-manager"."Users" ("Id", "Username", "Email", "PasswordHash", "FirstName", "LastName")
VALUES (
    gen_random_uuid(),
    'admin',
    'admin@taskmanager.com',
    '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYfZRw8bxHK',
    'Admin',
    'User'
) ON CONFLICT ("Username") DO NOTHING;

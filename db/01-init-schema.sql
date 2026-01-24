-- Create the task-manager schema
CREATE SCHEMA IF NOT EXISTS "task-manager";

-- Grant privileges to the database user
GRANT ALL PRIVILEGES ON SCHEMA "task-manager" TO taskmanager_user;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA "task-manager" TO taskmanager_user;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA "task-manager" TO taskmanager_user;

-- Set the default search path to include the schema
ALTER DATABASE taskmanager SET search_path TO "task-manager", public;

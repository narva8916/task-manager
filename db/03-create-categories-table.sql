-- Create Categories table in task-manager schema
CREATE TABLE IF NOT EXISTS "task-manager"."Categories" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" VARCHAR(100) UNIQUE NOT NULL,
    "Description" VARCHAR(500),
    "Color" VARCHAR(7), -- Hex color code for UI (#RRGGBB)
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE
);

-- Create indexes
CREATE INDEX IF NOT EXISTS idx_categories_name ON "task-manager"."Categories"("Name");
CREATE INDEX IF NOT EXISTS idx_categories_isactive ON "task-manager"."Categories"("IsActive");

-- Insert default categories
INSERT INTO "task-manager"."Categories" ("Name", "Description", "Color")
VALUES 
    ('Development', 'Software development tasks', '#3B82F6'),
    ('Design', 'UI/UX design tasks', '#8B5CF6'),
    ('Testing', 'Quality assurance and testing', '#10B981'),
    ('Documentation', 'Documentation and technical writing', '#F59E0B'),
    ('Bug Fix', 'Bug fixes and issue resolution', '#EF4444'),
    ('Meeting', 'Meetings and discussions', '#6366F1')
ON CONFLICT ("Name") DO NOTHING;

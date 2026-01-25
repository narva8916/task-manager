-- Create Tasks table in task-manager schema
CREATE TABLE IF NOT EXISTS "task-manager"."Tasks" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Title" VARCHAR(200) NOT NULL,
    "Description" TEXT NOT NULL,
    "CategoryId" UUID NOT NULL,
    "AssignedToUserId" UUID,
    "CreatedByUserId" UUID NOT NULL,
    "DueDate" TIMESTAMP NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, InProgress, Completed, Cancelled
    "Priority" VARCHAR(50) NOT NULL DEFAULT 'Medium', -- Low, Medium, High, Critical
    "CompletedAt" TIMESTAMP,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    
    -- Foreign keys
    CONSTRAINT fk_tasks_category FOREIGN KEY ("CategoryId") 
        REFERENCES "task-manager"."Categories"("Id") ON DELETE RESTRICT,
    CONSTRAINT fk_tasks_assigned_user FOREIGN KEY ("AssignedToUserId") 
        REFERENCES "task-manager"."Users"("Id") ON DELETE SET NULL,
    CONSTRAINT fk_tasks_created_by FOREIGN KEY ("CreatedByUserId") 
        REFERENCES "task-manager"."Users"("Id") ON DELETE RESTRICT,
    
    -- Constraints
    CONSTRAINT chk_status CHECK ("Status" IN ('Pending', 'InProgress', 'Completed', 'Cancelled')),
    CONSTRAINT chk_priority CHECK ("Priority" IN ('Low', 'Medium', 'High', 'Critical'))
);

-- Create indexes for performance
CREATE INDEX IF NOT EXISTS idx_tasks_category ON "task-manager"."Tasks"("CategoryId");
CREATE INDEX IF NOT EXISTS idx_tasks_assigned_user ON "task-manager"."Tasks"("AssignedToUserId");
CREATE INDEX IF NOT EXISTS idx_tasks_created_by ON "task-manager"."Tasks"("CreatedByUserId");
CREATE INDEX IF NOT EXISTS idx_tasks_status ON "task-manager"."Tasks"("Status");
CREATE INDEX IF NOT EXISTS idx_tasks_priority ON "task-manager"."Tasks"("Priority");
CREATE INDEX IF NOT EXISTS idx_tasks_due_date ON "task-manager"."Tasks"("DueDate");
CREATE INDEX IF NOT EXISTS idx_tasks_completed_at ON "task-manager"."Tasks"("CompletedAt");

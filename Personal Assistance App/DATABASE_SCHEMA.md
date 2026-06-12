# Supabase Schema — Minimal & Actionable

## Quick fixes
- 404 (user_preferences): create table `user_preferences`.
- SSL error: verify Supabase URL in MauiProgram and network (browser test, firewall/VPN).

## Essential tables (minimal fields)

-- subjects (supports weekly recurrence)
```sql
CREATE TABLE subjects (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  name TEXT NOT NULL,
  code TEXT,
  teacher_name TEXT,              -- instructor/teacher
  room TEXT,
  description TEXT,
  time_of_day TIME,               -- store class time
  recurrence_type TEXT DEFAULT 'none', -- 'none','daily','weekly'
  recurrence_days INT[],          -- weekday numbers 0=Sun..6=Sat for weekly
  start_date DATE,                -- series start (optional)
  end_date DATE,                  -- series end (optional)
  color TEXT,
  created_at TIMESTAMP DEFAULT now()
);
```

-- user_preferences (create to avoid 404)
```sql
CREATE TABLE user_preferences (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  display_name TEXT DEFAULT 'Student',
  enable_notifications BOOLEAN DEFAULT true,
  use_dark_mode BOOLEAN DEFAULT false,
  first_day_of_week TEXT DEFAULT 'Monday',
  created_at TIMESTAMP DEFAULT now()
);
```

(Other tables: tasks, events, reminders — create standard columns as needed.)

## Notes
- For recurring classes, compare weekday + time_of_day; a single date field is irrelevant for weekly recurrences.
- Use `recurrence_days` (int[]) or bitmask to represent weekdays.
- Store `time_of_day` as SQL TIME and compute occurrences in app code (consider timezone).

## Quick test in C# (pseudo)
```csharp
// check if subject occurs today at given time
bool OccursToday(Subject s, DateTime nowLocal) {
  if (s.RecurrenceType == "weekly")
	return s.RecurrenceDays.Contains((int)nowLocal.DayOfWeek)
		   && nowLocal.TimeOfDay == s.TimeOfDay;
  if (s.RecurrenceType == "daily")
	return nowLocal.TimeOfDay == s.TimeOfDay;
  return s.StartDate?.Date == nowLocal.Date; // single-event
}
```

## Quick steps
1. Run the two CREATE TABLE statements above for `subjects` and `user_preferences` in Supabase SQL editor.
2. Insert a test row for subjects with recurrence_days e.g. `{1,3,5}` for Mon/Wed/Fri.
3. Re-run app and check logs.

That's it — concise and focused on the recurring-subject case. Want me to also add a short ALTER TABLE script to migrate your existing `subjects` table?
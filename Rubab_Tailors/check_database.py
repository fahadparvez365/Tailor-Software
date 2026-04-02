import sqlite3
import os

# Database path — apna path yahan likho
db_path = r"E:\Rubab_Tailors\Rubab_Tailors\tailor_database.db"

# Check karo file exist karti hai ya nahi
if not os.path.exists(db_path):
    print(f"❌ Database file nahi mili: {db_path}")
    print("Sahi path likho upar db_path mein!")
    input("\nEnter dabao band karne ke liye...")
    exit()

print(f"✅ Database mili: {db_path}")
print("=" * 60)

conn = sqlite3.connect(db_path)
cursor = conn.cursor()

# Saari tables ki list
cursor.execute("SELECT name FROM sqlite_master WHERE type='table'")
tables = cursor.fetchall()

if not tables:
    print("❌ Database mein koi table nahi hai!")
else:
    print(f"📋 Tables found: {len(tables)}")
    print("=" * 60)

    for (table_name,) in tables:
        print(f"\n🗂️  Table: {table_name}")
        
        # Column info
        cursor.execute(f"PRAGMA table_info({table_name})")
        columns = cursor.fetchall()
        col_names = [col[1] for col in columns]
        print(f"   Columns: {', '.join(col_names)}")
        
        # Row count
        cursor.execute(f"SELECT COUNT(*) FROM {table_name}")
        count = cursor.fetchone()[0]
        print(f"   Total rows: {count}")
        
        # First 3 rows show karo
        if count > 0:
            cursor.execute(f"SELECT * FROM {table_name} LIMIT 3")
            rows = cursor.fetchall()
            print(f"   Sample data (first 3 rows):")
            for row in rows:
                print(f"   → {row}")
        else:
            print("   ⚠️  Table khali hai!")

print("\n" + "=" * 60)
print("✅ Check complete!")
conn.close()
input("\nEnter dabao band karne ke liye...")

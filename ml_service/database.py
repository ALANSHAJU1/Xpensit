import pyodbc
import pandas as pd

try:
    # Connect to SQL Server
    conn = pyodbc.connect(
        "DRIVER={ODBC Driver 17 for SQL Server};"
        "SERVER=localhost;"
        "DATABASE=XpensitDB;"
        "Trusted_Connection=yes;"
    )

    print("✅ Connected to SQL Server")

    # Test query
    query = "SELECT TOP 10 * FROM PersonalExpenses"

    # Load into DataFrame
    df = pd.read_sql(query, conn)

    print("\n📊 Personal Expenses Data:")
    print(df)

except Exception as e:
    print("❌ Connection Failed")
    print(e)
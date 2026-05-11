import pyodbc
import pandas as pd

def get_connection():

    conn = pyodbc.connect(
        "DRIVER={ODBC Driver 17 for SQL Server};"
        "SERVER=localhost;"
        "DATABASE=XpensitDB;"
        "Trusted_Connection=yes;"
    )

    return conn


def execute_query(query, params=None):

    conn = get_connection()

    try:

        df = pd.read_sql(
            query,
            conn,
            params=params
        )

        return df

    finally:
        conn.close()
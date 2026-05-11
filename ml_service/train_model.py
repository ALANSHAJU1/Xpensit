import pyodbc
import pandas as pd
from sklearn.ensemble import RandomForestRegressor
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import LabelEncoder
from sklearn.metrics import mean_absolute_error
import joblib
import os

# ---------------------------------
# DATABASE CONNECTION
# ---------------------------------

conn = pyodbc.connect(
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=localhost;"
    "DATABASE=XpensitDB;"
    "Trusted_Connection=yes;"
)

# ---------------------------------
# LOAD EXPENSE DATA
# ---------------------------------

query = """
SELECT UserId, Amount, Category, CreatedAt
FROM PersonalExpenses
"""

df = pd.read_sql(query, conn)

print("📊 Raw Data:")
print(df.head())

# ---------------------------------
# FEATURE ENGINEERING
# ---------------------------------

# Convert datetime
df['CreatedAt'] = pd.to_datetime(df['CreatedAt'])

# Extract month
df['Month'] = df['CreatedAt'].dt.month

# Encode category
encoder = LabelEncoder()
df['CategoryEncoded'] = encoder.fit_transform(df['Category'])

# Previous spending per user/category
df['PrevAmount'] = df.groupby(
    ['UserId', 'Category']
)['Amount'].shift(1)

# Rolling average
df['RollingAvg'] = df.groupby(
    ['UserId', 'Category']
)['Amount'].transform(
    lambda x: x.rolling(window=3, min_periods=1).mean()
)

# Expense frequency
df['Frequency'] = df.groupby(
    ['UserId', 'Category']
).cumcount() + 1

# Drop rows with null previous values
df = df.dropna()

print("\n🛠 Engineered Features:")
print(df.head())

# ---------------------------------
# TRAINING DATA
# ---------------------------------

X = df[
    ['UserId', 'Month', 'CategoryEncoded',
     'PrevAmount', 'RollingAvg', 'Frequency']
]

y = df['Amount']

# Split
X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.2, random_state=42
)

# ---------------------------------
# MODEL
# ---------------------------------

model = RandomForestRegressor(
    n_estimators=100,
    random_state=42
)

model.fit(X_train, y_train)

# ---------------------------------
# EVALUATION
# ---------------------------------

predictions = model.predict(X_test)

mae = mean_absolute_error(y_test, predictions)

print(f"\n📉 Mean Absolute Error: {mae:.2f}")

# ---------------------------------
# SAVE MODEL
# ---------------------------------

os.makedirs("model", exist_ok=True)

joblib.dump(model, "model/expense_model.pkl")
joblib.dump(encoder, "model/category_encoder.pkl")

print("\n✅ Model trained and saved successfully!")
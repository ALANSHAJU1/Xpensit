import joblib
import pandas as pd
from datetime import datetime

# ---------------------------------
# LOAD MODEL + ENCODER
# ---------------------------------

model = joblib.load("model/expense_model.pkl")
encoder = joblib.load("model/category_encoder.pkl")

# ---------------------------------
# PREDICTION FUNCTION
# ---------------------------------

def predict_expense(
    user_id,
    category,
    prev_amount,
    rolling_avg,
    frequency
):
    current_month = datetime.now().month

    # Encode category
    category_encoded = encoder.transform([category])[0]

    # Create dataframe
    input_data = pd.DataFrame([{
        'UserId': user_id,
        'Month': current_month,
        'CategoryEncoded': category_encoded,
        'PrevAmount': prev_amount,
        'RollingAvg': rolling_avg,
        'Frequency': frequency
    }])

    # Predict
    prediction = model.predict(input_data)[0]

    return round(prediction, 2)


# ---------------------------------
# TEST
# ---------------------------------

result = predict_expense(
    user_id=1,
    category="Food",
    prev_amount=150,
    rolling_avg=125,
    frequency=3
)

print(f"🔮 Predicted Next Expense: ₹{result}")
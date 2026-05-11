from fastapi import FastAPI
from pydantic import BaseModel,Field
import joblib
import pandas as pd
from datetime import datetime
import subprocess

# ---------------------------------
# LOAD MODEL + ENCODER
# ---------------------------------

model = joblib.load("model/expense_model.pkl")
encoder = joblib.load("model/category_encoder.pkl")

# ---------------------------------
# FASTAPI APP
# ---------------------------------

app = FastAPI(title="Xpensit ML Service")

# ---------------------------------
# REQUEST MODEL
# ---------------------------------

class PredictionRequest(BaseModel):
    userId: int = Field(...)
    category: str = Field(...)
    prevAmount: float = Field(...)
    rollingAvg: float = Field(...)
    frequency: int = Field(...)

# ---------------------------------
# HEALTH CHECK
# ---------------------------------

@app.get("/health")
def health():
    return {
        "status": "healthy",
        "service": "Xpensit ML Service"
    }

# ---------------------------------
# PREDICTION ENDPOINT
# ---------------------------------

# ---------------------------------
# PREDICTION ENDPOINT
# ---------------------------------

@app.post("/predict")
async def predict(request: PredictionRequest):

    print("\n📥 REQUEST:")
    print(request)

    current_month = datetime.now().month

    try:

        category_encoded = encoder.transform(
            [request.category]
        )[0]

    except:

        return {
            "success": False,
            "message": "Unknown category"
        }

    input_data = pd.DataFrame([{

        'UserId': request.userId,

        'Month': current_month,

        'CategoryEncoded': category_encoded,

        'PrevAmount': request.prevAmount,

        'RollingAvg': request.rollingAvg,

        'Frequency': request.frequency
    }])

    prediction = model.predict(input_data)[0]

    return {

        "success": True,

        "predictedAmount":
            round(float(prediction), 2)
    }

# ---------------------------------
# RETRAIN MODEL
# ---------------------------------

@app.post("/train")
def train():

    subprocess.run(["python", "train_model.py"])

    return {
        "success": True,
        "message": "Model retrained successfully"
    }
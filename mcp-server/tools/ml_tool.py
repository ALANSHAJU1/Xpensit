import requests

ML_SERVICE_URL = "http://127.0.0.1:8001/predict"


def predict_spending(
    user_id: int,
    category: str,
    prev_amount: float,
    rolling_avg: float,
    frequency: int
):

    payload = {
        "userId": user_id,
        "category": category,
        "prevAmount": prev_amount,
        "rollingAvg": rolling_avg,
        "frequency": frequency
    }

    try:

        response = requests.post(
            ML_SERVICE_URL,
            json=payload
        )

        data = response.json()

        return {
            "success": True,
            "prediction": data
        }

    except Exception as e:

        return {
            "success": False,
            "message": str(e)
        }
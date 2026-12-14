# import numpy as np
# import tensorflow as tf
# from sklearn.preprocessing import MinMaxScaler
# from flask import Flask, request, jsonify
# app = Flask(__name__)
# SEQ_LEN = 7      
# N_FEATURES = 4     
# EPOCHS = 20      
# BATCH_SIZE = 1
# def build_multi_lstm_model(seq_len, n_features):
#     print("【模型初始化】开始构建LSTM网络结构")
#     model = tf.keras.Sequential([
#         tf.keras.layers.Input(shape=(seq_len, n_features)),
#         tf.keras.layers.LSTM(64, return_sequences=True),
#         tf.keras.layers.Dropout(0.2),
#         tf.keras.layers.LSTM(32),
#         tf.keras.layers.Dense(16, activation='relu'),
#         tf.keras.layers.Dense(1)
#     ])
#     model.compile(optimizer='adam', loss='mse')
#     print("【模型初始化】LSTM模型构建完成，优化器：Adam，损失函数：均方误差MSE\n")
#     return model
# def create_simple_sequence(data):
#     print("【序列构造】使用7天历史数据作为预测输入")
#     print(f"【序列构造】序列长度：{SEQ_LEN} 天，特征数：{N_FEATURES} 个\n")
#     return data.reshape(1, SEQ_LEN, N_FEATURES)
# class EpochLog(tf.keras.callbacks.Callback):
#     def on_epoch_end(self, epoch, logs=None):
#         if logs and 'loss' in logs:
#             print(f"【迭代训练】第 {epoch+1}/{EPOCHS} 轮 | 训练损失MSE = {logs['loss']:.6f}")

# @app.route('/predict', methods=['POST'])
# def predict():
#     print("==================== 开始新的预测请求 ====================\n")
#     params = request.get_json()
#     history = params['history']
#     print("【原始输入数据】最近每日4特征（刷题总量,正确数,错误数,正确率）：")
#     for idx, row in enumerate(history):
#         print(f"第{idx+1}天 | 刷题总量：{row['total']} | 正确数：{row['correct']} | 错误数：{row['wrong']} | 正确率：{row['accuracy']}")
#     print()
#     if len(history) < SEQ_LEN:
#         print(f"【数据校验】历史数据仅{len(history)}天，不足{SEQ_LEN}天")
#         print("【预测结果】默认推荐刷题量：10 题\n")
#         return jsonify({"predict_num": 10})
#     data = np.array([
#         [item['total'], item['correct'], item['wrong'], item['accuracy']]
#         for item in history
#     ])
#     print(f"【矩阵转换】数据形状：{data.shape} (天数×特征数)")
#     scaler = MinMaxScaler(feature_range=(0, 1))
#     data_scaled = scaler.fit_transform(data)
#     print("【数据归一化】特征缩放到 0~1 区间完成")
#     print(f"【归一化示例】\n{np.round(data_scaled[:2],4)}\n")
#     X_pred = create_simple_sequence(data_scaled)
#     model = build_multi_lstm_model(SEQ_LEN, N_FEATURES)
#     print("【预测阶段】LSTM模型开始推理...")
#     pred_scaled = model.predict(X_pred, verbose=0)[0][0]
#     print(f"【预测中间值】归一化预测值：{pred_scaled:.4f}")
#     dummy = np.zeros((1, N_FEATURES))
#     dummy[0, 0] = pred_scaled
#     pred_num = scaler.inverse_transform(dummy)[0][0]
#     print(f"【预测结果】原始量纲预测值：{pred_num:.2f} 题")
#     final_num = max(5, min(int(round(pred_num)), 40))
#     print(f"【最终推荐】今日该题库刷题量：{final_num} 题\n")
#     print("========================================================\n")

#     return jsonify({"predict_num": final_num})

# if __name__ == '__main__':
#     print("LSTM多特征刷题预测服务已启动，端口：5006")
#     app.run(host='0.0.0.0', port=5006, debug=False)
import numpy as np
import tensorflow as tf
from sklearn.preprocessing import MinMaxScaler
from flask import Flask, request, jsonify
from sklearn.model_selection import train_test_split
np.random.seed(42)
tf.random.set_seed(42)
app = Flask(__name__)
SEQ_LEN = 7     
N_FEATURES = 4          
EPOCHS = 20         
BATCH_SIZE = 2
MIN_TRAIN_SAMPLES = 30 
def build_multi_lstm_model(seq_len, n_features):
    model = tf.keras.Sequential([
        tf.keras.layers.Input(shape=(seq_len, n_features)),
        tf.keras.layers.LSTM(64, return_sequences=True),
        tf.keras.layers.LSTM(32),
        tf.keras.layers.Dense(16, activation='relu'),
        tf.keras.layers.Dense(1)
    ])
    model.compile(optimizer='adam', loss='mse')
    return model
def build_train_data(data, seq_len):
    X, y = [], []
    for i in range(len(data) - seq_len):
        X.append(data[i:i+seq_len])
        y.append(data[i+seq_len][0])
    return np.array(X), np.array(y)
def build_predict_data(data):
    return data.reshape(1, SEQ_LEN, N_FEATURES)
class EpochLog(tf.keras.callbacks.Callback):
    def on_epoch_end(self, epoch, logs=None):
        if logs and 'loss' in logs:
            print(f"【模型训练】第 {epoch+1}/{EPOCHS} 轮 | 损失MSE = {logs['loss']:.6f}")

@app.route('/predict', methods=['POST'])
def predict():
    print("==================== 开始新的预测请求 ====================\n")
    params = request.get_json()
    history = params['history']
    total_days = len(history)
    print("【原始输入数据】最近每日4特征（刷题总量,正确数,错误数,正确率）：")
    for idx, row in enumerate(history):
        print(f"第{idx+1}天 | 刷题总量：{row['total']} | 正确数：{row['correct']} | 错误数：{row['wrong']} | 正确率：{row['accuracy']}")
    print(f"\n【数据总量】总样本天数：{total_days} 天")
    if total_days < SEQ_LEN:
        if total_days == 0:
            print(f"【结果】无历史样本，返回固定推荐：10 题\n")
            final_num = 10
        else:
            total_list = [row['total'] for row in history]
            avg_num = np.mean(total_list)
            final_num = max(5, min(int(round(avg_num)), 40))
            print(f"【计算】历史平均值：{avg_num:.2f} 题 | 最终推荐：{final_num} 题\n")
        print("========================================================\n")
        return jsonify({"predict_num": final_num})
    data = np.array([[item['total'], item['correct'], item['wrong'], item['accuracy']] for item in history])
    scaler = MinMaxScaler(feature_range=(0, 1))
    data_scaled = scaler.fit_transform(data)
    print("【数据处理】归一化完成")
    latest_data = data_scaled[-SEQ_LEN:]
    X_pred = build_predict_data(latest_data)
    model = build_multi_lstm_model(SEQ_LEN, N_FEATURES)
    if total_days >= MIN_TRAIN_SAMPLES:
        print(f"【模式】样本充足({total_days}≥{MIN_TRAIN_SAMPLES})，启动模型训练...")
        X_train, y_train = build_train_data(data_scaled, SEQ_LEN)
        if len(X_train) > 0:
            model.fit(
                X_train, y_train,
                epochs=EPOCHS,
                batch_size=BATCH_SIZE,
                callbacks=[EpochLog()],
                verbose=0
            )
            print("【训练完成】模型训练结束，开始预测")
    else:
        print(f"【模式】样本不足({total_days}<{MIN_TRAIN_SAMPLES})，使用固定推理模式")
    pred_scaled = model.predict(X_pred, verbose=0)[0][0]
    dummy = np.zeros((1, N_FEATURES))
    dummy[0, 0] = pred_scaled
    pred_num = scaler.inverse_transform(dummy)[0][0]
    final_num = max(5, min(int(round(pred_num)), 40))
    print(f"\n【预测结果】原始值：{pred_num:.2f} 题 | 最终推荐：{final_num} 题")
    print("========================================================\n")

    return jsonify({"predict_num": final_num})

if __name__ == '__main__':
    print("="*60)
    print("LSTM 自适应刷题预测服务（样本多训练/少固定）")
    print(f"训练阈值：≥{MIN_TRAIN_SAMPLES}天训练 | <{MIN_TRAIN_SAMPLES}天固定推理")
    print("服务端口：5006")
    print("="*60)
    app.run(host='0.0.0.0', port=5006, debug=False)
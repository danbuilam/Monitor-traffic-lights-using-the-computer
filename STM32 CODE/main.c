#include "main.h"

UART_HandleTypeDef huart1;


void SystemClock_Config(void);
static void MX_GPIO_Init(void);
static void MX_USART1_UART_Init(void);
/*========================================Khai bao bien=================================*/
uint8_t receive_data[1];
uint8_t maled[11] = {0xc0, 0xf9, 0xa4, 0xb0, 0x99, 0x92, 0x82, 0xf8, 0x80, 0x90, 0xff};
uint32_t led_7thanh, led_don;
uint8_t save_data[4];
uint8_t temp1, temp2;


/*========================================Chuong trinh con phuc vu ngat UART============*/
void USART1_IRQHandler(void)
{
  HAL_UART_IRQHandler(&huart1);
	/*Phat hien va luu gia tri cua LED don*/
	if(temp1 == 'L')
	{
		save_data[1] = receive_data[0];
		temp1 = 0;
	}
	if(temp1 == 'H')
	{
		save_data[0] = receive_data[0];
		temp1 = 'L';
	}
	if((receive_data[0] == 'A') && (temp1 == 0))
	{
		temp1 = 'H';
	}	
	
	
	/*Phat hien va luu gia tri cua LED 7 thanh*/
	if(temp2 == 'L')
	{
		save_data[3] = receive_data[0];
		temp2 = 0;
	}
	if(temp2 == 'H')
	{
		save_data[2] = receive_data[0];
		temp2 = 'L';
	}
	if((receive_data[0] == 'B') && (temp2 == 0))
	{
		temp2 = 'H';
	}
	
	
	/*San sang nhan du lieu tiep theo*/
	HAL_UART_Receive_IT(&huart1, (uint8_t*) receive_data, 1);
}
/*=========================================Chuong trinh hien thi LED 7 thanh=============*/
void hienthi_LED7thanh(uint32_t dulieu)
{
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_15, maled[dulieu] & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_8, (maled[dulieu] >> 1) & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_7, (maled[dulieu] >> 2) & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_5, (maled[dulieu] >> 3) & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_6, (maled[dulieu] >> 4) & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_12, (maled[dulieu] >> 5) & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_4, (maled[dulieu] >> 6) & 0x01);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_3, (maled[dulieu] >> 7) & 0x01);
}
void hienthi_4LED7thanh(uint32_t dulieu)
{
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_12, GPIO_PIN_SET); HAL_GPIO_WritePin(GPIOB, GPIO_PIN_13|GPIO_PIN_15|GPIO_PIN_14, GPIO_PIN_RESET);
	hienthi_LED7thanh(dulieu/1000);
	HAL_Delay(5);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_15, GPIO_PIN_SET); HAL_GPIO_WritePin(GPIOB, GPIO_PIN_13|GPIO_PIN_14|GPIO_PIN_12, GPIO_PIN_RESET);
	hienthi_LED7thanh(dulieu%1000/100);
	HAL_Delay(5);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_13, GPIO_PIN_SET); HAL_GPIO_WritePin(GPIOB, GPIO_PIN_12|GPIO_PIN_14|GPIO_PIN_15, GPIO_PIN_RESET);
	hienthi_LED7thanh(dulieu%1000%100/10);
	HAL_Delay(5);
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_14, GPIO_PIN_SET); HAL_GPIO_WritePin(GPIOB, GPIO_PIN_15|GPIO_PIN_12|GPIO_PIN_13, GPIO_PIN_RESET);
	hienthi_LED7thanh(dulieu%1000%100%10);
	HAL_Delay(5);
}
/*====================================Chuong trinh hien thi LED don==================================*/
void hienthi_LEDdon(uint32_t dulieu)
{
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_0, dulieu & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_1, (dulieu >> 1) & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_2, (dulieu >> 2) & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_3, (dulieu >> 3) & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_4, (dulieu >> 4) & 0x01);
	HAL_GPIO_WritePin(GPIOA, GPIO_PIN_5, (dulieu >> 5) & 0x01);
}
#if 0
	Bùi Lâm Ðan nè
#endif
int main(void)
{
  HAL_Init();
  SystemClock_Config();

  MX_GPIO_Init();
  MX_USART1_UART_Init();
	
	/* Ngat nhan du lieu UART */
	HAL_UART_Receive_IT(&huart1, (uint8_t*) receive_data, 1);
	
	
	for(uint32_t i=0; i<10; i++)
	{
		HAL_GPIO_WritePin(GPIOC, GPIO_PIN_13, GPIO_PIN_RESET);
		HAL_Delay(200);
		HAL_GPIO_WritePin(GPIOC, GPIO_PIN_13, GPIO_PIN_SET);
		HAL_Delay(200);
	}
  while (1)
  {
		led_7thanh = save_data[2] * 256 + save_data[3];
		led_don = save_data[0] * 256 + save_data[1];
		
		hienthi_4LED7thanh(led_7thanh);
		hienthi_LEDdon(led_don);
  }
  /* USER CODE END 3 */
}

/**
  * @brief System Clock Configuration
  * @retval None
  */
void SystemClock_Config(void)
{
  RCC_OscInitTypeDef RCC_OscInitStruct = {0};
  RCC_ClkInitTypeDef RCC_ClkInitStruct = {0};

  /** Initializes the RCC Oscillators according to the specified parameters
  * in the RCC_OscInitTypeDef structure.
  */
  RCC_OscInitStruct.OscillatorType = RCC_OSCILLATORTYPE_HSI;
  RCC_OscInitStruct.HSIState = RCC_HSI_ON;
  RCC_OscInitStruct.HSICalibrationValue = RCC_HSICALIBRATION_DEFAULT;
  RCC_OscInitStruct.PLL.PLLState = RCC_PLL_NONE;
  if (HAL_RCC_OscConfig(&RCC_OscInitStruct) != HAL_OK)
  {
    Error_Handler();
  }

  /** Initializes the CPU, AHB and APB buses clocks
  */
  RCC_ClkInitStruct.ClockType = RCC_CLOCKTYPE_HCLK|RCC_CLOCKTYPE_SYSCLK
                              |RCC_CLOCKTYPE_PCLK1|RCC_CLOCKTYPE_PCLK2;
  RCC_ClkInitStruct.SYSCLKSource = RCC_SYSCLKSOURCE_HSI;
  RCC_ClkInitStruct.AHBCLKDivider = RCC_SYSCLK_DIV1;
  RCC_ClkInitStruct.APB1CLKDivider = RCC_HCLK_DIV1;
  RCC_ClkInitStruct.APB2CLKDivider = RCC_HCLK_DIV1;

  if (HAL_RCC_ClockConfig(&RCC_ClkInitStruct, FLASH_LATENCY_0) != HAL_OK)
  {
    Error_Handler();
  }
}

/**
  * @brief USART1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_USART1_UART_Init(void)
{

  /* USER CODE BEGIN USART1_Init 0 */

  /* USER CODE END USART1_Init 0 */

  /* USER CODE BEGIN USART1_Init 1 */

  /* USER CODE END USART1_Init 1 */
  huart1.Instance = USART1;
  huart1.Init.BaudRate = 9600;
  huart1.Init.WordLength = UART_WORDLENGTH_8B;
  huart1.Init.StopBits = UART_STOPBITS_1;
  huart1.Init.Parity = UART_PARITY_NONE;
  huart1.Init.Mode = UART_MODE_TX_RX;
  huart1.Init.HwFlowCtl = UART_HWCONTROL_NONE;
  huart1.Init.OverSampling = UART_OVERSAMPLING_16;
  if (HAL_UART_Init(&huart1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN USART1_Init 2 */

  /* USER CODE END USART1_Init 2 */

}

/**
  * @brief GPIO Initialization Function
  * @param None
  * @retval None
  */

static void MX_GPIO_Init(void)
{
  GPIO_InitTypeDef GPIO_InitStruct = {0};
/* USER CODE BEGIN MX_GPIO_Init_1 */
/* USER CODE END MX_GPIO_Init_1 */

  /* GPIO Ports Clock Enable */
  __HAL_RCC_GPIOC_CLK_ENABLE();
  __HAL_RCC_GPIOA_CLK_ENABLE();
  __HAL_RCC_GPIOB_CLK_ENABLE();

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOC, GPIO_PIN_13, GPIO_PIN_RESET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOA, GPIO_PIN_2|GPIO_PIN_3|GPIO_PIN_4|GPIO_PIN_5|GPIO_PIN_0|GPIO_PIN_1
                          |GPIO_PIN_12|GPIO_PIN_15, GPIO_PIN_RESET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOB, GPIO_PIN_12|GPIO_PIN_13|GPIO_PIN_14|GPIO_PIN_15
                          |GPIO_PIN_3|GPIO_PIN_4|GPIO_PIN_5|GPIO_PIN_6
                          |GPIO_PIN_7, GPIO_PIN_RESET);

  /*Configure GPIO pin : PC13 */
  GPIO_InitStruct.Pin = GPIO_PIN_13;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(GPIOC, &GPIO_InitStruct);

  /*Configure GPIO pins : PA2 PA3 PA4 PA5
                           PA6 PA7 PA11 PA12
                           PA15 */
  GPIO_InitStruct.Pin = GPIO_PIN_2|GPIO_PIN_3|GPIO_PIN_4|GPIO_PIN_5|GPIO_PIN_0|GPIO_PIN_1
                          |GPIO_PIN_12|GPIO_PIN_15;
													
													
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_MEDIUM;
  HAL_GPIO_Init(GPIOA, &GPIO_InitStruct);

  /*Configure GPIO pins : PB12 PB13 PB14 PB15
                           PB3 PB4 PB5 PB6
                           PB7 */
  GPIO_InitStruct.Pin = GPIO_PIN_3|GPIO_PIN_4|GPIO_PIN_5|GPIO_PIN_6
                          |GPIO_PIN_7|GPIO_PIN_8|GPIO_PIN_15|GPIO_PIN_12|GPIO_PIN_14
                          |GPIO_PIN_13;
													
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_MEDIUM;
  HAL_GPIO_Init(GPIOB, &GPIO_InitStruct);

/* USER CODE BEGIN MX_GPIO_Init_2 */
/* USER CODE END MX_GPIO_Init_2 */
}

/* USER CODE BEGIN 4 */

/* USER CODE END 4 */

/**
  * @brief  This function is executed in case of error occurrence.
  * @retval None
  */
void Error_Handler(void)
{
  /* USER CODE BEGIN Error_Handler_Debug */
  /* User can add his own implementation to report the HAL error return state */
  __disable_irq();
  while (1)
  {
  }
  /* USER CODE END Error_Handler_Debug */
}

#ifdef  USE_FULL_ASSERT
/**
  * @brief  Reports the name of the source file and the source line number
  *         where the assert_param error has occurred.
  * @param  file: pointer to the source file name
  * @param  line: assert_param error line source number
  * @retval None
  */
void assert_failed(uint8_t *file, uint32_t line)
{
  /* USER CODE BEGIN 6 */
  /* User can add his own implementation to report the file name and line number,
     ex: printf("Wrong parameters value: file %s on line %d\r\n", file, line) */
  /* USER CODE END 6 */
}
#endif /* USE_FULL_ASSERT */

// pch.cpp: файл исходного кода, соответствующий предварительно скомпилированному заголовочному файлу

#include "pch.h"

#include <Windows.h>

extern "C" __declspec(dllexport) int Add(int a, int b)
{
	return a + b;
}

extern "C" __declspec(dllexport) int Sub(int a, int b)
{
	return a - b;
}

extern "C" __declspec(dllexport) int Mul(int a, int b)
{
	return a * b;
}

extern "C" __declspec(dllexport) int Div(int a, int b)
{
	return a / b;
}

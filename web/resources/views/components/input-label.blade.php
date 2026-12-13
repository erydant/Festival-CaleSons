@props(['value'])

<label {{ $attributes->merge(['class' => 'block font-medium text-sm text-primary-700 dark:text-accent-200']) }}>
    {{ $value ?? $slot }}
</label>
